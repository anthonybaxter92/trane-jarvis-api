CREATE TABLE ServiceAccount
(
    AssetId         VARCHAR(16) NOT NULL,
    Title           NVARCHAR(100) NOT NULL,
    Owner           NVARCHAR(100) NOT NULL,
    LastPassword    NVARCHAR(100) NOT NULL,
    PlantId         INT NOT NULL,
    Quantity        INT NOT NULL,
    CreatedAt       DATETIME NOT NULL CONSTRAINT DF_ServiceAccount_CreatedAt Default(GetDate()),
    UpdatedAt       DATETIME NULL CONSTRAINT DF_ServiceAccount_UpdatedAt Default(GetDate()),
    DeletedAt       DATETIME NULL,
    CONSTRAINT PK_ServiceAccount PRIMARY KEY (AssetId)
);
