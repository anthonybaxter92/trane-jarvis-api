CREATE TABLE Inventory_Categories (
    Inventory_Category_Id	INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Inventory_Category_Id PRIMARY KEY,
    [Name]			VARCHAR(255) NOT NULL,
	[Description]	VARCHAR(255) NOT NULL,
    Create_At		DATETIME2 CONSTRAINT DF_Inventory_Categories_Create_At DEFAULT(GETDATE()),
    Updated_At		DATETIME2 CONSTRAINT DF_Inventory_Categories_Updated_At DEFAULT(GETDATE()),
    Deleted_At		DATETIME2
);
