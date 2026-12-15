using CatalogDedupe.Core.Matching;
using CatalogDedupe.Core.Models;
using Xunit;

namespace CatalogDedupe.Tests;

public class MatchEngineTests
{
    private static ProductRecord Record(string vendor, string id, string name, string brand, string category, decimal price) =>
        new()
        {
            SourceVendor = vendor,
            SourceRowId = id,
            RawName = name,
            RawBrand = brand,
            RawCategory = category,
            Price = price,
            NormalizedName = name,
            NormalizedBrand = brand,
            NormalizedCategory = category
        };

    [Fact]
    public void IdenticalRecordsFromDifferentVendors_AreAutoMerged()
    {
        var left = Record("VendorA", "1", "Daylite Daypack 13L", "Osprey", "backpacks", 65m);
        var right = Record("VendorB", "1", "Daylite Daypack 13L", "Osprey", "backpacks", 65m);

        var engine = new MatchEngine();
        var result = engine.Score(left, right);

        Assert.Equal(MatchDecision.AutoMerge, result.Decision);
    }

    [Fact]
    public void UnrelatedRecords_AreNotMatched()
    {
        var left = Record("VendorA", "1", "Daylite Daypack 13L", "Osprey", "backpacks", 65m);
        var right = Record("VendorB", "2", "Kitchen Blender 900W", "Braun", "appliances", 40m);

        var engine = new MatchEngine();
        var result = engine.Score(left, right);

        Assert.Equal(MatchDecision.NoMatch, result.Decision);
    }

    [Fact]
    public void FindMatches_OnlyComparesAcrossDifferentVendors()
    {
        var records = new List<ProductRecord>
        {
            Record("VendorA", "1", "Daylite Daypack 13L", "Osprey", "backpacks", 65m),
            Record("VendorA", "2", "Daylite Daypack 13L", "Osprey", "backpacks", 65m), // same-vendor duplicate — should be ignored
        };

        var engine = new MatchEngine();
        var matches = engine.FindMatches(records);

        Assert.Empty(matches);
    }

    [Fact]
    public void FindMatches_GroupsOnlyWithinSameBrandAndCategoryBlock()
    {
        var records = new List<ProductRecord>
        {
            Record("VendorA", "1", "Daylite Daypack 13L", "Osprey", "backpacks", 65m),
            Record("VendorB", "1", "Daylite Daypack 13L", "Osprey", "backpacks", 65m),
            Record("VendorC", "1", "Trail Jacket", "Patagonia", "jackets", 120m),
        };

        var engine = new MatchEngine();
        var matches = engine.FindMatches(records);

        Assert.Single(matches);
        Assert.Equal(MatchDecision.AutoMerge, matches[0].Decision);
    }
}
