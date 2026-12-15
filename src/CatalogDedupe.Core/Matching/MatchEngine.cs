using CatalogDedupe.Core.Models;

namespace CatalogDedupe.Core.Matching;

/// <summary>
/// Finds likely duplicate product records across vendor sources.
///
/// To avoid comparing every record against every other record (O(n^2)), records
/// are first "blocked" into buckets that share a normalized brand + category —
/// only records within the same bucket are compared. This mirrors the blocking
/// strategy used by the SQL Server-side candidate-pair procedure in
/// sql/GetCandidatePairs.sql, which is the path used for larger batches where
/// loading everything into memory first isn't practical.
/// </summary>
public sealed class MatchEngine
{
    private readonly MatchRules _rules;

    public MatchEngine(MatchRules? rules = null)
    {
        _rules = rules ?? new MatchRules();
    }

    public IReadOnlyList<MatchCandidate> FindMatches(IReadOnlyList<ProductRecord> records)
    {
        var results = new List<MatchCandidate>();

        var blocks = records
            .GroupBy(r => (r.NormalizedBrand, r.NormalizedCategory))
            .Where(g => g.Count() > 1);

        foreach (var block in blocks)
        {
            var items = block.ToList();
            for (var i = 0; i < items.Count; i++)
            {
                for (var j = i + 1; j < items.Count; j++)
                {
                    // Two rows from the same source file are not "duplicates to merge" —
                    // only cross-vendor pairs are candidates.
                    if (items[i].SourceVendor == items[j].SourceVendor)
                        continue;

                    var candidate = Score(items[i], items[j]);
                    if (candidate.Decision != MatchDecision.NoMatch)
                        results.Add(candidate);
                }
            }
        }

        return results;
    }

    public MatchCandidate Score(ProductRecord left, ProductRecord right)
    {
        var nameScore = StringSimilarity.Similarity(
            left.NormalizedName ?? left.RawName,
            right.NormalizedName ?? right.RawName);

        var priceScore = PriceScore(left.Price, right.Price);

        var combined = (nameScore * _rules.NameWeight) + (priceScore * _rules.PriceWeight);

        var decision = combined switch
        {
            var s when s >= _rules.AutoMergeThreshold => MatchDecision.AutoMerge,
            var s when s >= _rules.ReviewThreshold => MatchDecision.NeedsReview,
            _ => MatchDecision.NoMatch
        };

        return new MatchCandidate
        {
            Left = left,
            Right = right,
            Score = combined,
            Decision = decision
        };
    }

    private double PriceScore(decimal left, decimal right)
    {
        if (left == 0 && right == 0) return 1.0;
        if (left == 0 || right == 0) return 0.0;

        var diff = Math.Abs(left - right);
        var baseline = Math.Max(left, right);
        var relativeDiff = (double)(diff / baseline);

        if (relativeDiff <= _rules.PriceTolerance) return 1.0;

        // Linear falloff beyond tolerance, floored at 0.
        return Math.Max(0.0, 1.0 - relativeDiff);
    }
}
