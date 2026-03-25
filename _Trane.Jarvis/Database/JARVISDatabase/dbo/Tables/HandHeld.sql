CREATE TABLE [dbo].[HandHeld] (
    [AssetId]              VARCHAR (16)   NOT NULL,
    [DeviceName]           NVARCHAR (100) NOT NULL,
    [StatusName]           VARCHAR (50)   NOT NULL,
    [ModelName]            VARCHAR (50)   NOT NULL,
    [HandHeldSerialNumber] NVARCHAR (100) NOT NULL,
    [PlantId]              INT            NOT NULL,
    [AreaId]               INT            NOT NULL,
    [Soti]                 BIT            NOT NULL,
    [CreatedAt]            DATETIME       CONSTRAINT [DF_HandHeld_CreatedAt] DEFAULT (getdate()) NOT NULL,
    [UpdatedAt]            DATETIME       NULL,
    [DeletedAt]            DATETIME       NULL,
    CONSTRAINT [PK_HandHeld] PRIMARY KEY CLUSTERED ([AssetId] ASC)
);
GO

