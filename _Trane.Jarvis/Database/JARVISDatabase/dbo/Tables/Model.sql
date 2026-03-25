CREATE TABLE [dbo].[Model] (
    [ModelId]      INT            IDENTITY (1, 1) NOT NULL,
    [ModelName]    NVARCHAR (50)  NOT NULL,
    [Description]  NVARCHAR (255) NOT NULL,
    [CategoryName] VARCHAR (50)   NOT NULL,
    [CreatedAt]    DATETIME       CONSTRAINT [DF_Model_CreatedAt] DEFAULT (getdate()) NULL,
    [UpdatedAt]    DATETIME       CONSTRAINT [DF_Moedel_UpdatedAt] DEFAULT (getdate()) NULL,
    [DeletedAt]    DATETIME       NULL,
    CONSTRAINT [PK_Model] PRIMARY KEY CLUSTERED ([ModelName] ASC),
    CONSTRAINT [CK_Model_CategoryName] CHECK ([CategoryName]='Ups' OR [CategoryName]='Scanner' OR [CategoryName]='Lan' OR [CategoryName]='Impresoras' OR [CategoryName]='Computadora' OR [CategoryName]='Celulares' OR [CategoryName]='Ap' OR [CategoryName]='HandHeld')
);
GO

