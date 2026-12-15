namespace CatalogDedupe.Core.Matching;

/// <summary>
/// Configurable thresholds for the match engine, documented here so the
/// matching behaviour is auditable rather than tuned by feel.
/// </summary>
public sealed class MatchRules
{
    /// <summary>Minimum combined score to auto-merge two records as the same product.</summary>
    public double AutoMergeThreshold { get; init; } = 0.90;

    /// <summary>Minimum combined score to flag a pair for manual review instead of discarding it.</summary>
    public double ReviewThreshold { get; init; } = 0.75;

    /// <summary>Weight given to product name similarity in the combined score.</summary>
    public double NameWeight { get; init; } = 0.7;

    /// <summary>Weight given to price proximity in the combined score.</summary>
    public double PriceWeight { get; init; } = 0.3;

    /// <summary>Two prices within this fraction of each other are treated as a full price match.</summary>
    public double PriceTolerance { get; init; } = 0.05;
}
