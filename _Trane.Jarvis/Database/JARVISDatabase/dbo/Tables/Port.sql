CREATE TABLE [dbo].[Port](
	PortId		INT IDENTITY(1,1) NOT NULL,
	PortName	VARCHAR(50) NOT NULL,
	SwitchId	VARCHAR(16) NOT NULL, --AssetId de Switch
	PortStatus	VARCHAR(20),--Disponible, En uso, Dañado
	VlanId		VARCHAR(16)  null,--AssetId de vlan
	CreatedAt	DATETIME NOT NULL CONSTRAINT DF_Port_CreatedAt default(getdate()),
	UpdatedAt	DATETIME NULL CONSTRAINT DF_Port_UpdatedAt default(getdate()),
	DeletedAt	DATETIME	NULL
)
GO

--AssetPorts(
--SwitchId VARCHAR(16), --Swtich AssetId
--ChildAssetId VARCHAR(16) --Computer,Printer,etc.
--PortName VARCHAR(50))





