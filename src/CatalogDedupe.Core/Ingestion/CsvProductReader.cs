using System.Globalization;
using CatalogDedupe.Core.Models;

namespace CatalogDedupe.Core.Ingestion;

/// <summary>
/// Minimal CSV reader for the sample vendor files. Deliberately dependency-free —
/// the sample data has no embedded commas or quoted fields, so a full CSV parser
/// isn't needed here. Swap in a library like CsvHelper for messier real-world files.
/// Expected columns: RowId,Name,Brand,Category,Price
/// </summary>
public static class CsvProductReader
{
    public static List<ProductRecord> Read(string filePath, string vendorName)
    {
        var records = new List<ProductRecord>();
        var lines = File.ReadAllLines(filePath);

        // First line is the header — skip it.
        for (var i = 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;

            var fields = line.Split(',');
            if (fields.Length < 5) continue;

            records.Add(new ProductRecord
            {
                SourceVendor = vendorName,
                SourceRowId = fields[0].Trim(),
                RawName = fields[1].Trim(),
                RawBrand = fields[2].Trim(),
                RawCategory = fields[3].Trim(),
                Price = decimal.Parse(fields[4].Trim(), CultureInfo.InvariantCulture)
            });
        }

        return records;
    }
}
