using System.Globalization;
using System.Text.RegularExpressions;

namespace CatalogDedupe.Core.Cleansing;

/// <summary>
/// Cleans and normalizes free-text product fields so that records from different
/// vendors can be compared on a level footing before matching.
/// </summary>
public static partial class ProductNameCleaner
{
    /// <summary>
    /// Collapses runs of whitespace, strips punctuation that carries no matching
    /// signal, and title-cases the result for consistent display and comparison.
    /// </summary>
    public static string NormalizeName(string rawName)
    {
        if (string.IsNullOrWhiteSpace(rawName))
            return string.Empty;

        var cleaned = WhitespaceRegex().Replace(rawName.Trim(), " ");
        cleaned = PunctuationRegex().Replace(cleaned, "");

        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(cleaned.ToLowerInvariant());
    }

    /// <summary>
    /// Category labels are compared, not displayed prominently, so they're
    /// normalized to lowercase rather than title-cased.
    /// </summary>
    public static string NormalizeCategory(string rawCategory)
    {
        if (string.IsNullOrWhiteSpace(rawCategory))
            return string.Empty;

        var cleaned = WhitespaceRegex().Replace(rawCategory.Trim(), " ");
        return cleaned.ToLowerInvariant();
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    [GeneratedRegex(@"[^\w\s/-]")]
    private static partial Regex PunctuationRegex();
}
