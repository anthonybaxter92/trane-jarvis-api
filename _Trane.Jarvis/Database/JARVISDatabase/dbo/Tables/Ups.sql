CREATE TABLE Ups
(
	AssetId				VARCHAR(16) NOT NULL,
	UpsTitle			NVARCHAR(100) NOT NULL,	--a. Title 
	ModelName			NVARCHAR(100) NOT NULL,	--b. Modelo 
	UpsSerialNumber		NVARCHAR(100) NOT NULL,	--c. Serial Number 
	IdfName				NVARCHAR(100) NOT NULL,	--d. IDF --e. IDF:Alias 
	[Ip] 				NVARCHAR(100) NOT NULL,	--f.	IP 
	SwitchName			NVARCHAR(100)	NOT NULL, --g. Switch    --h.Switch:Serial number (Numero de serie del switch seleccionado) 
	PortName			NVARCHAR(50)	NOT NULL, --I. Puerto Switch (Inventario switches) 
	Coments				NVARCHAR(400)   NOT NULL, --J. Comentarios 
	CreatedAt			DATETIME		NOT NULL,
    UpdatedAt			DATETIME NULL,
    DeletedAt			DATETIME NULL,
	CONSTRAINT PK_Ups PRIMARY KEY (AssetId)
)