-- Server-side blocking: instead of loading every raw record into application
-- memory and comparing all pairs (O(n^2)), this procedure lets SQL Server use
-- the IX_RawProductRecord_Block index to return only pairs of records that
-- already share a normalized brand + category and come from different vendors.
-- For large batches this cuts the number of pairs the C# match engine has to
-- score by orders of magnitude, mirroring the same blocking approach used
-- in-memory by CatalogDedupe.Core.Matching.MatchEngine for smaller runs.

CREATE OR ALTER PROCEDURE dbo.GetCandidatePairs
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.Id                AS LeftId,
        a.SourceVendor      AS LeftVendor,
        a.SourceRowId       AS LeftRowId,
        b.Id                AS RightId,
        b.SourceVendor      AS RightVendor,
        b.SourceRowId       AS RightRowId,
        a.NormalizedBrand,
        a.NormalizedCategory
    FROM dbo.RawProductRecord a
    INNER JOIN dbo.RawProductRecord b
        ON a.NormalizedBrand = b.NormalizedBrand
       AND a.NormalizedCategory = b.NormalizedCategory
       AND a.SourceVendor < b.SourceVendor  -- avoids duplicate (A,B)/(B,A) pairs and same-vendor pairs
    ORDER BY a.NormalizedBrand, a.NormalizedCategory;
END
GO
