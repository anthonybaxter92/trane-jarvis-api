CREATE TABLE [dbo].[AssetType]
(
	[AssetTypeId] INT NOT NULL,
	AssetTypeName VARCHAR(50) NOT NULL,
	CategoryName VARCHAR(50) NOT NULL,
	CONSTRAINT PK_AssetType PRIMARY KEY (AssetTypeId),
	CONSTRAINT CK_AssetTypeName CHECK (AssetTypeName IN (
	'Celulares','Líneas celulares','Accesorios','Computadoras','Handhelds','Cuentas de servicio','Otros dispositivos', 
	'Candados', 'Impresoras','Scanners', 'Switches','UPS','VLANS','Access Point','Kronos','IDF','Dispositivos OT','CCTV','Patch panel')),
	CONSTRAINT CK_AssetCategoryName CHECK (CategoryName IN ('Equipos', 'Redes')),

)
