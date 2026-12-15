namespace CatalogDedupe.Core.Cleansing;

/// <summary>
/// Maps known spelling/formatting variants of a brand name to a single canonical form.
/// In a production system this would be backed by a database table maintained
/// alongside the matching rules; here it's an in-memory seed for demonstration.
/// </summary>
public static class BrandAliasMap
{
    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["north face"] = "The North Face",
        ["the north face"] = "The North Face",
        ["tnf"] = "The North Face",
        ["nike inc"] = "Nike",
        ["nike"] = "Nike",
        ["patagonia inc"] = "Patagonia",
        ["patagonia"] = "Patagonia",
        ["osprey packs"] = "Osprey",
        ["osprey"] = "Osprey",
        ["black diamond equipment"] = "Black Diamond",
        ["black diamond"] = "Black Diamond",
    };

    public static string Resolve(string rawBrand)
    {
        var key = rawBrand.Trim();
        return Aliases.TryGetValue(key, out var canonical) ? canonical : key;
    }
}
