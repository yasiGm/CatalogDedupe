namespace CatalogDedupe.Core.Models;

/// <summary>
/// A single product listing as ingested from one vendor's source file, before cleansing.
/// </summary>
public sealed class ProductRecord
{
    public required string SourceVendor { get; init; }
    public required string SourceRowId { get; init; }
    public required string RawName { get; init; }
    public required string RawBrand { get; init; }
    public required string RawCategory { get; init; }
    public decimal Price { get; init; }

    // Populated by the cleansing step.
    public string? NormalizedName { get; set; }
    public string? NormalizedBrand { get; set; }
    public string? NormalizedCategory { get; set; }
}
