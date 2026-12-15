# Catalog Deduplication & Cleansing Engine

[![CI](https://github.com/yasiGm/CatalogDedupe/actions/workflows/ci.yml/badge.svg)](https://github.com/yasiGm/CatalogDedupe/actions/workflows/ci.yml)

A .NET / SQL Server pipeline that ingests product listings from multiple vendor
sources, cleanses messy free-text fields, and matches likely duplicate
products across vendors — with tunable, documented matching rules and a
SQL Server-side blocking strategy for scaling past what fits comfortably in
memory.

> **Why this project exists:** in my last role as a software engineer I worked on
> large-scale entity matching and data cleansing — reconciling records
> that describe the same real-world thing but arrive from different sources
> with inconsistent formatting. That work was on proprietary company data and
> isn't something I can share. This project rebuilds the same category of
> problem — cleansing, fuzzy matching, blocking for performance, rule
> documentation — from scratch, on a synthetic retail dataset, so the
> underlying skills are visible in a repo I can actually show.

## The problem

Three vendors each publish their own product catalog as a CSV export. The
same physical product often appears under slightly different names, brand
spellings, and prices across vendors:

| Vendor A | Vendor B | Vendor C |
|---|---|---|
| `Daylite Daypack 13L` / Osprey / $65.00 | `Daylite Daypack 13L` / Osprey / $66.50 | `Daylite Daypack 13L` / Osprey Packs / $64.00 |
| `Trail Runner Jacket` / The North Face | `Trail Runner Jacket` / TNF | `Trail Runner Jacket` / north face |

The goal is to merge these into one canonical catalog and flag genuine
ambiguous cases for human review, without a person manually cross-checking
every row.

## Architecture

```
data/samples/*.csv          -- raw vendor exports (synthetic sample data)
        |
        v
CatalogDedupe.Core.Ingestion.CsvProductReader   -- parses rows into ProductRecord
        |
        v
CatalogDedupe.Core.Cleansing                    -- cleans + normalizes fields
  - ProductNameCleaner       (whitespace, punctuation, casing)
  - BrandAliasMap            (known brand-name variants -> one canonical form)
        |
        v
CatalogDedupe.Core.Matching.MatchEngine         -- blocks + scores + decides
  - blocks records by (NormalizedBrand, NormalizedCategory) to avoid O(n^2)
  - scores name similarity (Levenshtein-based) + price proximity
  - decides: AutoMerge / NeedsReview / NoMatch, per MatchRules thresholds
        |
        v
CatalogDedupe.Pipeline (console app)            -- runs the above, prints a report
CatalogDedupe.Core.Persistence.CatalogRepository -- optional: persists results to SQL Server
sql/schema.sql, sql/GetCandidatePairs.sql        -- SQL Server-side blocking for large batches
```

The in-memory `MatchEngine` blocking strategy and the SQL Server
`GetCandidatePairs` stored procedure implement the *same idea* at two
different scales: for a batch small enough to hold in memory, block and
score in C#; for a much larger batch, let SQL Server do the blocking first
(using an index on the normalized columns) so the application only ever
scores pairs that already share a brand and category.

## Matching rules (documented, not tuned by feel)

Defined in [`MatchRules.cs`](src/CatalogDedupe.Core/Matching/MatchRules.cs):

| Rule | Value | Reasoning |
|---|---|---|
| Name similarity weight | 70% | The product name carries most of the matching signal |
| Price proximity weight | 30% | A secondary signal — helpful to disambiguate near-identical names, but prices legitimately vary a little between vendors |
| Price tolerance | 5% | Prices within 5% of each other score as a full match; beyond that, score falls off linearly |
| Auto-merge threshold | ≥ 0.90 combined score | High-confidence match — safe to merge automatically |
| Needs-review threshold | 0.75 – 0.90 | Plausible match, but confident enough to flag for a human rather than merge or discard |
| Below 0.75 | No match | Not surfaced as a candidate at all |

Two records are only ever compared if they come from **different vendors**
and share the same **normalized brand + category** — two rows from the same
source file are never treated as duplicates of each other.

## Running it

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
# Run the pipeline against the sample vendor data (no database required)
dotnet run --project src/CatalogDedupe.Pipeline

# Run the unit tests
dotnet test
```

The pipeline runs entirely in memory against `data/samples/*.csv` — no SQL
Server instance is needed to see it work. SQL Server persistence
(`CatalogDedupe.Core.Persistence.CatalogRepository`) is an optional component
and is not wired into the console app yet; to set up the schema and the
blocking stored procedure:

```bash
sqlcmd -S <server> -i sql/schema.sql
sqlcmd -S <server> -i sql/GetCandidatePairs.sql
```

## Tests

`CatalogDedupe.Tests` covers the cleansing and matching logic in
isolation (no database or file I/O needed):

- string similarity scoring (identical, unrelated, case-insensitive, minor-typo cases)
- name/category normalization (whitespace, punctuation, casing)
- brand alias resolution
- the match engine's blocking behaviour (same-vendor pairs excluded, cross-block pairs excluded, decision thresholds)

## Tech stack

C# / .NET 8 · SQL Server (T-SQL, stored procedures, indexing for blocking) ·
ADO.NET (`Microsoft.Data.SqlClient`, parameterised queries) · xUnit

## Notes on scope

This is a from-scratch demonstration project built specifically for my
portfolio — the domain (retail product catalogs), the data (synthetic), and
the code are all original and unrelated to any employer's business or data.
