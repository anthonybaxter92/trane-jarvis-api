CREATE TABLE [dbo].[Scanner](
	AssetId			VARCHAR(16) NOT NULL,
	PlantId				INT NOT NULL,			--a. Planta (Catálogo) 
	AreaId				INT NOT NULL,			--b. Área (Catálogo) 
	OnVti				BIT NOT NULL,			--c. On Vti (True/False) 
	StationName			NVARCHAR(100) NOT NULL, --d. Estación (Abierto) 
	BrandName			VARCHAR(50) NOT NULL,   --e. Marca (Catálogo) 
	ModelName			VARCHAR(50) NOT NULL,   --f. Modelo (Catálogo)
	ScannerSerialNumber	NVARCHAR(100) NOT NULL,	--g. Numero de serie (Escaneable) 
	OnComputer			BIT NOT NULL,			--h. On computer )True/False) 
	ServiceTag			NVARCHAR(100) NOT NULL, --i. Service Tag (Alfanumérico) 
	Config				BIT NOT NULL,			--j. Config (USB o COM) 
	CreatedAt			DATETIME NOT NULL,
    UpdatedAt			DATETIME NULL,
	DeletedAt			DATETIME,
	CONSTRAINT PK_Scanner PRIMARY KEY (AssetId)

)
GO