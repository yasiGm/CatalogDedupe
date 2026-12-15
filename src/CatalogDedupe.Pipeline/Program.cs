using CatalogDedupe.Core.Ingestion;
using CatalogDedupe.Core.Matching;
using CatalogDedupe.Core.Models;
using CatalogDedupe.Core.Cleansing;

Console.WriteLine("=== Catalog Deduplication Pipeline ===\n");

var sampleDataDir = FindSampleDataDirectory();

var vendorFiles = new (string VendorName, string FileName)[]
{
    ("VendorA", "vendor_a.csv"),
    ("VendorB", "vendor_b.csv"),
    ("VendorC", "vendor_c.csv"),
};

var allRecords = new List<ProductRecord>();

foreach (var (vendorName, fileName) in vendorFiles)
{
    var path = Path.Combine(sampleDataDir, fileName);
    if (!File.Exists(path))
    {
        Console.WriteLine($"  ! Skipping {vendorName} - sample file not found at {path}");
        continue;
    }

    var records = CsvProductReader.Read(path, vendorName);
    Console.WriteLine($"  Ingested {records.Count} records from {vendorName}");
    allRecords.AddRange(records);
}

Console.WriteLine();
Console.WriteLine("Cleansing records...");

foreach (var record in allRecords)
{
    record.NormalizedName = ProductNameCleaner.NormalizeName(record.RawName);
    record.NormalizedBrand = BrandAliasMap.Resolve(record.RawBrand);
    record.NormalizedCategory = ProductNameCleaner.NormalizeCategory(record.RawCategory);
}

Console.WriteLine($"Cleansed {allRecords.Count} records.\n");

Console.WriteLine("Running match engine...");
var engine = new MatchEngine();
var matches = engine.FindMatches(allRecords);

var autoMergeCount = matches.Count(m => m.Decision == MatchDecision.AutoMerge);
var needsReviewCount = matches.Count(m => m.Decision == MatchDecision.NeedsReview);

Console.WriteLine($"Found {matches.Count} candidate pairs: {autoMergeCount} auto-merge, {needsReviewCount} needs review.\n");

foreach (var match in matches.OrderByDescending(m => m.Score))
{
    Console.WriteLine(
        $"  [{match.Decision,-11}] {match.Score:P0}  " +
        $"{match.Left.SourceVendor}:'{match.Left.NormalizedName}' <-> " +
        $"{match.Right.SourceVendor}:'{match.Right.NormalizedName}'");
}

Console.WriteLine("\nDone. (No database connection required for this run - see README for optional SQL Server persistence.)");

static string FindSampleDataDirectory()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null)
    {
        var candidate = Path.Combine(dir.FullName, "data", "samples");
        if (Directory.Exists(candidate))
            return candidate;
        dir = dir.Parent;
    }

    throw new DirectoryNotFoundException(
        "Could not locate the data/samples directory relative to the executable. " +
        "Run this project from within the repository (e.g. `dotnet run --project src/CatalogDedupe.Pipeline`).");
}
