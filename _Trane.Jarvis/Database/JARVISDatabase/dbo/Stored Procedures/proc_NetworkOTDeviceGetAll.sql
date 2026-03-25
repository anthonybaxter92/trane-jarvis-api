-- =============================================
-- Author:		Cesar Llanes
-- ALTER date: 23/Feb/2025
-- Description:	Obtiene lista de OTDevice de Redes
-- =============================================
CREATE PROCEDURE dbo.proc_NetworkOTDeviceGetAll
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		ot.AssetId,
		ot.OTDeviceName,		--a.Title (alfanumérico) 
		ot.SwitchName,			--b.Switch (Inventario de switches) 
		s.SwitchSerialNumber,	--c.Switch: Serial number (num de serie del switch seleccionado) 
		s.MacAddress,			--d.Switch MAC Address (Mac address del switch seleccionado) 
		ot.PatchPanelName,		--e.Patch panel (Catálogo)
		ot.NodeName,			--f.Nodo (Catálogo) 
		ot.PortName,			--g.Puerto switch (Catálogo) 
		pl.PlantName,			--h.Planta (Catálogo) 
		ot.IdfName,				--i.IDF (Inventario) 
		V.VlanName,				--j.VLAM (Inventario) 	
		a.AreaName				--k.VLAN:Area (Area del VLAN seleccionado)
	FROM OTDevice ot
	INNER JOIN Switch s		ON ot.SwitchName = s.SwitchName
	INNER JOIN Plant pl		ON ot.PlantId = pl.PlantId
	INNER JOIN Vlan V		ON ot.VlanName = V.VlanName
	INNER JOIN Area A		ON v.AreaId  = A.AreaId
	Where ot.DeletedAt IS NULL

END
GO