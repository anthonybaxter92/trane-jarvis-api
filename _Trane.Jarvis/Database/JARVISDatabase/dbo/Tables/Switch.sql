CREATE TABLE Switch (
    AssetId     VARCHAR(16) NOT NULL,
    SwitchName	VARCHAR(50) NOT NULL,
    PcTypeName	VARCHAR(50) NOT NULL,--ok
    SwitchSerialNumber NVARCHAR(100) NOT NULL,
	IdfId		VARCHAR(16) NOT NULL,
    IpAddress	NVARCHAR(100) NOT NULL,
    MacAddress	NVARCHAR(100) NOT NULL,
    Core		NVARCHAR(255) NOT NULL,
    Ap			NVARCHAR(255) NULL,
    PortsNumber INT NULL,
    DamagedPorts INT NULL,
    Coments		NVARCHAR(355) NULL,
	CreatedAt	DATETIME NOT NULL,
    UpdatedAt	DATETIME NULL,
    DeletedAt   DATETIME NULL
);