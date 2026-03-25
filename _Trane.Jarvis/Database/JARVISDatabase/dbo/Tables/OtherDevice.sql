CREATE TABLE OtherDevice(
    AssetId				VARCHAR(100) NOT NULL,
	OtherDeviceName		NVARCHAR(100) NOT NULL, --a. Device (Nombre)
	PatchPanelName		VARCHAR(50)	NOT NULL,	--b. Patch panel (Catálogo) 
	NodeName			VARCHAR(50)	NOT NULL,	--c. Nodo (Catálogo) 
	SwitchName			VARCHAR(50)	NOT NULL,	--d. Switch (Inventario) --e. Switch:Serial number (Número de serie del switch seleccionado) 
	PortName			VARCHAR(50)	NOT NULL,	--f. Puerto Switch (Catálogo) 
	IdfName				VARCHAR(50)	NOT NULL,	--g. IDF (Inventario) 
	VlanName			VARCHAR(50) NOT NULL,	--h. VLAN (Inventario) 
	PlantId				INT NOT NULL,			--i. Planta (Catálogo) 	
	CreatedAt			DATETIME	NOT NULL,
    UpdatedAt			DATETIME	NULL,
    DeletedAt			DATETIME	NULL
)
GO