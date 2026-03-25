CREATE TABLE Models (
    Model_id	    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Models_Id PRIMARY KEY,
    [Name]			VARCHAR(255) NOT NULL,
	[Description]	VARCHAR(255) NOT NULL,
    Brand_Id        INT NOT NULL,
    Created_At		DATETIME2 CONSTRAINT DF_Models_Created_At DEFAULT(GETDATE()),
    Updated_At		DATETIME2 CONSTRAINT DF_Models_Updated_At DEFAULT(GETDATE()),
    Deleted_At		DATETIME2,
    FOREIGN KEY (Brand_Id) REFERENCES Brands(Brand_Id)
);
