CREATE TABLE [dbo].[AccessPoint] (
    [AssetId]                 VARCHAR (16)   NOT NULL,
    [AccessPointName]         NVARCHAR (100) NOT NULL,
    [PlantId]                 INT            NOT NULL,
    [Ip]                      NVARCHAR (100) NOT NULL,
    [ModelName]               VARCHAR (50)   NOT NULL,
    [AccessPointSerialNumber] NVARCHAR (100) NOT NULL,
    [MacAddress]              NVARCHAR (100) NOT NULL,
    [PatchPanelName]          VARCHAR (50)   NOT NULL,
    [NodeName]                VARCHAR (50)   NOT NULL,
    [SwitchName]              VARCHAR (50)   NOT NULL,
    [PortName]                VARCHAR (20)   NOT NULL,
    [IdfName]                 VARCHAR (50)   NOT NULL,
    [CreatedAt]               DATETIME       CONSTRAINT [DF_AccessPoint_CreatedAt] DEFAULT (getdate()) NOT NULL,
    [UpdatedAt]               DATETIME       NULL,
    [DeletedAt]               DATETIME       NULL,
    CONSTRAINT [PK_AccessPoint] PRIMARY KEY CLUSTERED ([AssetId] ASC)
);
GO

