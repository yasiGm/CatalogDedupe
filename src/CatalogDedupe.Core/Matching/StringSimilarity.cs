namespace CatalogDedupe.Core.Matching;

/// <summary>
/// Lightweight string similarity utilities used by the match engine.
/// No external dependency — implemented directly so the scoring logic
/// is easy to unit test and reason about.
/// </summary>
public static class StringSimilarity
{
    /// <summary>
    /// Levenshtein edit distance between two strings.
    /// </summary>
    public static int LevenshteinDistance(string a, string b)
    {
        a ??= string.Empty;
        b ??= string.Empty;

        var lenA = a.Length;
        var lenB = b.Length;
        var distances = new int[lenA + 1, lenB + 1];

        for (var i = 0; i <= lenA; i++) distances[i, 0] = i;
        for (var j = 0; j <= lenB; j++) distances[0, j] = j;

        for (var i = 1; i <= lenA; i++)
        {
            for (var j = 1; j <= lenB; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                distances[i, j] = Math.Min(
                    Math.Min(distances[i - 1, j] + 1, distances[i, j - 1] + 1),
                    distances[i - 1, j - 1] + cost);
            }
        }

        return distances[lenA, lenB];
    }

    /// <summary>
    /// Normalized similarity in [0, 1], where 1 means identical strings (case-insensitive),
    /// derived from Levenshtein distance relative to the longer string's length.
    /// </summary>
    public static double Similarity(string a, string b)
    {
        a ??= string.Empty;
        b ??= string.Empty;

        if (a.Length == 0 && b.Length == 0) return 1.0;

        var maxLen = Math.Max(a.Length, b.Length);
        if (maxLen == 0) return 1.0;

        var distance = LevenshteinDistance(a.ToLowerInvariant(), b.ToLowerInvariant());
        return 1.0 - (double)distance / maxLen;
    }
}
