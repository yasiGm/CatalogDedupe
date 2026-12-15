namespace CatalogDedupe.Core.Models;

/// <summary>
/// The outcome of comparing two product records.
/// </summary>
public enum MatchDecision
{
    NoMatch,
    NeedsReview,
    AutoMerge
}
