using CatalogDedupe.Core.Cleansing;
using Xunit;

namespace CatalogDedupe.Tests;

public class ProductNameCleanerTests
{
    [Theory]
    [InlineData("  trail   runner  jacket ", "Trail Runner Jacket")]
    [InlineData("DAYLITE DAYPACK, 13L", "Daylite Daypack 13L")]
    public void NormalizeName_CleansWhitespaceAndCasing(string input, string expected)
    {
        Assert.Equal(expected, ProductNameCleaner.NormalizeName(input));
    }

    [Fact]
    public void NormalizeName_EmptyInput_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, ProductNameCleaner.NormalizeName("   "));
    }

    [Theory]
    [InlineData("north face", "The North Face")]
    [InlineData("TNF", "The North Face")]
    [InlineData("The North Face", "The North Face")]
    [InlineData("Unbranded Co", "Unbranded Co")]
    public void BrandAliasMap_ResolvesKnownVariants(string raw, string expected)
    {
        Assert.Equal(expected, BrandAliasMap.Resolve(raw));
    }
}
