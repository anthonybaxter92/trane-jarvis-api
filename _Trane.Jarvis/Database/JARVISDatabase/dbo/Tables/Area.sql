CREATE TABLE [dbo].[Area] (
    [AreaId]      INT            IDENTITY (1, 1) NOT NULL,
    [AreaName]    NVARCHAR (200) NOT NULL,
    [Description] NVARCHAR (255) NOT NULL,
    [CreatedAt]   DATETIME       CONSTRAINT [DF_Area_CreatedAt] DEFAULT (getdate()) NULL,
    [UpdatedAt]   DATETIME       CONSTRAINT [DF_Area_UpdatedAt] DEFAULT (getdate()) NULL,
    [DeletedAt]   DATETIME       NULL,
    CONSTRAINT [PK_Area] PRIMARY KEY CLUSTERED ([AreaId] ASC)
);
GO

