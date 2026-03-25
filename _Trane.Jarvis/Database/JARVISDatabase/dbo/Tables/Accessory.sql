CREATE TABLE [dbo].[Accessory]
(
    AssetId             	VARCHAR(16) NOT NULL,
    InvoiceNumber       	VARCHAR(50) NOT NULL,
    InvoiceDate         	DATETIME NOT NULL,
    AccessorySerialNumber 	VARCHAR(50) NOT NULL,
    BrandName           	VARCHAR(50) NOT NULL,
    ModelName           	VARCHAR(50) NOT NULL,
    ProviderName        	VARCHAR(50) NOT NULL,
    ArticleId           	INT NOT NULL,
    Cpo 					VARCHAR(50) NOT NULL,
    CpoRitm 				VARCHAR(50) NOT NULL,
    RemissionRitm  			VARCHAR(20) NOT NULL,
    RITMReceivedDate  		DATETIME 	NOT NULL,
    CreatedAt               DATETIME 	NOT NULL CONSTRAINT DF_Accessory_CreatedAt DEFAULT(GETDATE()),
    UpdatedAt               DATETIME 	NOT NULL CONSTRAINT DF_Accessory_UpdatedAt DEFAULT(GETDATE()),
    DeletedAt           	DATETIME 	NULL
)
GO
