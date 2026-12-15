-- Schema for the Catalog Deduplication project.
-- Run this once against a SQL Server database to create the tables used by
-- CatalogDedupe.Core.Persistence.CatalogRepository.

CREATE TABLE dbo.RawProductRecord (
    Id                  INT IDENTITY(1,1)  PRIMARY KEY,
    SourceVendor        NVARCHAR(50)       NOT NULL,
    SourceRowId         NVARCHAR(50)       NOT NULL,
    RawName              NVARCHAR(200)     NOT NULL,
    RawBrand             NVARCHAR(100)     NOT NULL,
    RawCategory          NVARCHAR(100)     NOT NULL,
    Price                DECIMAL(10,2)     NOT NULL,
    NormalizedName       NVARCHAR(200)     NULL,
    NormalizedBrand      NVARCHAR(100)     NULL,
    NormalizedCategory   NVARCHAR(100)     NULL,
    IngestedAtUtc        DATETIME2         NOT NULL CONSTRAINT DF_RawProductRecord_IngestedAtUtc DEFAULT SYSUTCDATETIME(),

    CONSTRAINT UQ_RawProductRecord_Vendor_Row UNIQUE (SourceVendor, SourceRowId)
);
GO

-- Supports the blocking strategy used by GetCandidatePairs.sql: records are
-- only compared against others that share a normalized brand + category.
CREATE INDEX IX_RawProductRecord_Block
    ON dbo.RawProductRecord (NormalizedBrand, NormalizedCategory);
GO

CREATE TABLE dbo.MatchResult (
    Id             INT IDENTITY(1,1)  PRIMARY KEY,
    LeftVendor     NVARCHAR(50)       NOT NULL,
    LeftRowId      NVARCHAR(50)       NOT NULL,
    RightVendor    NVARCHAR(50)       NOT NULL,
    RightRowId     NVARCHAR(50)       NOT NULL,
    Score          FLOAT              NOT NULL,
    Decision       NVARCHAR(20)       NOT NULL,
    CreatedAtUtc   DATETIME2          NOT NULL CONSTRAINT DF_MatchResult_CreatedAtUtc DEFAULT SYSUTCDATETIME()
);
GO
