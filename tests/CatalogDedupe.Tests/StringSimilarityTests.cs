using CatalogDedupe.Core.Matching;
using Xunit;

namespace CatalogDedupe.Tests;

public class StringSimilarityTests
{
    [Fact]
    public void IdenticalStrings_ReturnFullSimilarity()
    {
        Assert.Equal(1.0, StringSimilarity.Similarity("Trail Runner Jacket", "Trail Runner Jacket"));
    }

    [Fact]
    public void CompletelyDifferentStrings_ReturnLowSimilarity()
    {
        var score = StringSimilarity.Similarity("Trail Runner Jacket", "Kitchen Blender");
        Assert.True(score < 0.4, $"Expected low similarity, got {score}");
    }

    [Theory]
    [InlineData("Trail Runner Jacket", "trail runner jacket")]
    [InlineData("OSPREY DAYLITE 13", "osprey daylite 13")]
    public void Similarity_IsCaseInsensitive(string a, string b)
    {
        Assert.Equal(1.0, StringSimilarity.Similarity(a, b));
    }

    [Fact]
    public void MinorTypo_StillScoresHigh()
    {
        var score = StringSimilarity.Similarity("Daylite Daypack 13L", "Daylite Daypak 13L");
        Assert.True(score > 0.9, $"Expected a near-match score, got {score}");
    }
}
