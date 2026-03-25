CREATE TABLE Article_Types (
    Article_Type_Id	    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Articles_Id PRIMARY KEY,
    [Name]			    VARCHAR(255) NOT NULL,
	[Description]	    VARCHAR(255) NOT NULL,
    Create_At		    DATETIME2 CONSTRAINT DF_Article_Created_At DEFAULT(GETDATE()),
    Updated_At		    DATETIME2 CONSTRAINT DF_Article_Updated_At DEFAULT(GETDATE()),
    Deleted_At	    	DATETIME2
);
