CREATE TABLE [dbo].[Kronos] (
    [AssetId]        VARCHAR (16)   NOT NULL,
    [KronosTitle]    NVARCHAR (100) NOT NULL,
    [Ip]             NVARCHAR (100) NOT NULL,
    [PlantId]        INT            NOT NULL,
    [AreaId]         INT            NOT NULL,
    [PatchPanelName] VARCHAR (50)   NOT NULL,
    [NodeName]       VARCHAR (50)   NOT NULL,
    [SwitchName]     VARCHAR (50)   NOT NULL,
    [PortName]       VARCHAR (50)   NOT NULL,
    [IdfName]        VARCHAR (50)   NOT NULL,
    [CreatedAt]      DATETIME2 (7)  NOT NULL,
    [UpdatedAt]      DATETIME2 (7)  NULL,
    [DeletedAt]      DATETIME       NULL,
    CONSTRAINT [PK_Kronos] PRIMARY KEY CLUSTERED ([AssetId] ASC)
);
GO

