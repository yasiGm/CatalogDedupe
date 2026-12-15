namespace CatalogDedupe.Core.Models;

/// <summary>
/// The result of comparing two product records from different vendors.
/// </summary>
public sealed class MatchCandidate
{
    public required ProductRecord Left { get; init; }
    public required ProductRecord Right { get; init; }
    public double Score { get; init; }
    public MatchDecision Decision { get; init; }
}
