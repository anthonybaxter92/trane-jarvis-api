CREATE TABLE [dbo].[Cctv] (
    [AssetId]        VARCHAR (16)   NOT NULL,
    [CctvName]       NVARCHAR (100) NOT NULL,
    [PatchPanelName] VARCHAR (50)   NOT NULL,
    [NodeName]       VARCHAR (20)   NOT NULL,
    [SwitchName]     VARCHAR (50)   NOT NULL,
    [PortName]       VARCHAR (20)   NOT NULL,
    [IdfName]        VARCHAR (50)   NOT NULL,
    [CreatedAt]      DATETIME       CONSTRAINT [DF_Cctv_CreatedAt] DEFAULT (getdate()) NOT NULL,
    [UpdatedAt]      DATETIME       NULL,
    [DeletedAt]      DATETIME       NULL,
    CONSTRAINT [PK_cctv] PRIMARY KEY CLUSTERED ([AssetId] ASC)
);
GO

