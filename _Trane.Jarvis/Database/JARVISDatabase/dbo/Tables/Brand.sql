CREATE TABLE [dbo].[Brand] (
    [BrandId]      INT            IDENTITY (1, 1) NOT NULL,
    [BrandName]    VARCHAR (50)   NOT NULL,
    [Description]  NVARCHAR (255) NOT NULL,
    [CategoryName] NVARCHAR (50)  NOT NULL,
    [CreatedAt]    DATETIME       CONSTRAINT [DF_Brand_CreatedAt] DEFAULT (getdate()) NULL,
    [UpdatedAt]    DATETIME       CONSTRAINT [DF_Brand_UpdatedAt] DEFAULT (getdate()) NULL,
    [DeletedAt]    DATETIME       NULL,
    CONSTRAINT [PK_Brand] PRIMARY KEY CLUSTERED ([BrandName] ASC)
);
GO

