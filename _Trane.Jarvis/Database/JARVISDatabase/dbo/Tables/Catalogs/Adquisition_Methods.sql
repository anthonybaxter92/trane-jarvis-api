CREATE TABLE Adquisition_Methods (
    Adquisition_Method_Id	INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Adquisition_Methods_Id PRIMARY KEY,
    [Name]			        VARCHAR(255) NOT NULL,
	[Description]	        VARCHAR(255) NOT NULL,
    Create_At		        DATETIME2 CONSTRAINT DF_Adquisition_Methods_Created_At DEFAULT(GETDATE()),
    Updated_At		        DATETIME2 CONSTRAINT DF_Adquisition_Methods_Updated_At DEFAULT(GETDATE()),
    Deleted_At		        DATETIME2
);
