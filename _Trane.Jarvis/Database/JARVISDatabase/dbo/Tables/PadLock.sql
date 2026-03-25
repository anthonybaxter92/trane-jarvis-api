CREATE TABLE [dbo].[PadLock] (
    [AssetId]     VARCHAR (16)   NOT NULL,
    [PadLockName] VARCHAR (50) NOT NULL,
    [Code1]       NVARCHAR (50)  NOT NULL,
    [Code2]       NVARCHAR (50)  NOT NULL,
    [Code3]       NVARCHAR (50)  NOT NULL,
    [IdfName]     VARCHAR (50)   NOT NULL,
    CreatedAt	DATETIME NOT NULL CONSTRAINT DF_PadLock_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt	DATETIME NULL CONSTRAINT DF_PadLock_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt	DATETIME NULL
    CONSTRAINT [PK_Padlock] PRIMARY KEY CLUSTERED ([AssetId] ASC)
);
GO

