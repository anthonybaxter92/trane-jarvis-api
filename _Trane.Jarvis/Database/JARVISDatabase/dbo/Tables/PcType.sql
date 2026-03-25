CREATE TABLE dbo.PcType (
    PcTypeId  INT Identity(1,1) NOT NULL,
    PcTypeName			NVARCHAR(50) NOT NULL,
	PcTypeDescription	NVARCHAR(255) NOT NULL,
    CreatedAt		DATETIME CONSTRAINT DF_PcType_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt		DATETIME CONSTRAINT DF_PcType_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt		DATETIME
);
GO