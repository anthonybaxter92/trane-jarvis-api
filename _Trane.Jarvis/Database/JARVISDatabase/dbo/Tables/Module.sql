CREATE TABLE dbo.Module (
    ModuleId		INT IDENTITY(1,1) NOT NULL,
    ModuleName		VARCHAR(50) NOT NULL,
    Description	    VARCHAR(255) NOT NULL,
    CreatedAt		DATETIME CONSTRAINT DF_Modules_CreateAT DEFAULT(GETDATE()),
    UpdatedAt		DATETIME NULL,
    DeletedAt		DATETIME NULL,
    CONSTRAINT PK_Modules_ModuleId PRIMARY KEY(ModuleId)
);
GO