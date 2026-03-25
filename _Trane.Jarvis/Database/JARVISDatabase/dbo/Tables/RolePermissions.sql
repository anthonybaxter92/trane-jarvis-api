CREATE TABLE dbo.RolePermissions (
    RolePermissionId	INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RolePermissions PRIMARY KEY,
    RoleId			INT NOT NULL,
    ModuleId		INT NOT NULL,
    Permission		INT NOT NULL CONSTRAINT DF_RolePermissions_Permission DEFAULT(0),
    CreateAT		DATETIME CONSTRAINT DF_RolePermissions_CreateAT DEFAULT(GETDATE())
);
GO