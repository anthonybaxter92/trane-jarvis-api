CREATE TABLE dbo.Ou (
    OuId            INT Identity(1,1) NOT NULL,
    OuName			NVARCHAR(50) NOT NULL,
	Description	NVARCHAR(255) NOT NULL,
    CreatedAt		DATETIME CONSTRAINT DF_Ou_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt		DATETIME CONSTRAINT DF_Ou_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt		DATETIME
);
GO