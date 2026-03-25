CREATE TABLE Carriers (
    Carrier_Id      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Carriers_Id PRIMARY KEY,
    [Name]			VARCHAR(255) NOT NULL,
	[Description]	VARCHAR(255) NOT NULL,
    Created_At		DATETIME2 CONSTRAINT DF_Carriers_Created_At DEFAULT(GETDATE()),
    Updated_At		DATETIME2 CONSTRAINT DF_Carriers_Updated_At DEFAULT(GETDATE()),
    Deleted_At		DATETIME2
);
