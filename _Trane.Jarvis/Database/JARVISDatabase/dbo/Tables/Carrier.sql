CREATE TABLE [dbo].[Carrier]
(
	CarrierId INT Identity(1,1) NOT NULL,
	[CarrierName] VARCHAR(30) NOT NULL,
	Description NVARCHAR(255) NOT NULL,
    CreatedAt		DATETIME CONSTRAINT DF_Carrier_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt		DATETIME CONSTRAINT DF_Carrier_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt		DATETIME
	CONSTRAINT PK_Carrier PRIMARY KEY (CarrierName)
)
