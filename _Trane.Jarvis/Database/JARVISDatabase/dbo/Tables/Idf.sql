CREATE TABLE [dbo].[Idf] (
    [AssetId]   VARCHAR (16) NOT NULL,
    [IdfName]   VARCHAR (50) NOT NULL,
    [AliasName] VARCHAR (50) NOT NULL,
    [PlantId]   INT          NOT NULL,
    [CreatedAt] DATETIME     NOT NULL,
    [UpdatedAt] DATETIME     NULL,
    [DeletedAt] DATETIME     NULL
);
GO

