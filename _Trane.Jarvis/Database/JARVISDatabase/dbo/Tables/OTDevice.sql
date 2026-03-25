CREATE TABLE [dbo].[OTDevice] (
    [AssetId]        VARCHAR (16)  NOT NULL,
    [OTDeviceName]   NVARCHAR (100) NOT NULL,
    [SwitchName]     VARCHAR (50)   NOT NULL,
    [PatchPanelName] VARCHAR (50)   NOT NULL,
    [NodeName]       VARCHAR (50)   NOT NULL,
    [PortName]       VARCHAR (50)   NOT NULL,
    [PlantId]        INT            NOT NULL,
    [IdfId]        VARCHAR (16)   NOT NULL,
    [VlanId]       VARCHAR (16)   NOT NULL,
    [CreatedAt]      DATETIME       CONSTRAINT [DF_OTDevice_CreatedAt] DEFAULT (getdate()) NOT NULL,
    [UpdatedAt]      DATETIME       NULL,
    [DeletedAt]      DATETIME       NULL,
    CONSTRAINT [PK_OTDevice] PRIMARY KEY CLUSTERED ([AssetId] ASC)
);
GO

