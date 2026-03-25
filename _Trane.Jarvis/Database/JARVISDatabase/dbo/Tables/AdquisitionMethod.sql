CREATE TABLE [dbo].[AdquisitionMethod]
(
AdquisitionMethodId INT Identity(1,1) NOT NULL,
Name VARCHAR(30) NOT NULL,
Description NVARCHAR(255) NOT NULL,
CreatedAt		DATETIME CONSTRAINT DF_AdquisitionMethod_CreatedAt DEFAULT(GETDATE()),
UpdatedAt		DATETIME CONSTRAINT DF_AdquisitionMethod_UpdatedAt DEFAULT(GETDATE()),
DeletedAt		DATETIME
CONSTRAINT PK_AdquisitionMethod PRIMARY KEY (Name)

)
