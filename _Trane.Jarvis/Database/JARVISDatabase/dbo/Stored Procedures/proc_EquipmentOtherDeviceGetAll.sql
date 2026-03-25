-- =============================================
-- Author:		Cesar Llanes
-- Create date: 14/Feb/2025
-- Description:	Obtiene lista de OtherDevice de Equipment
-- =============================================
-- CREATE PROCEDURE [dbo].[proc_NetworkOtherDeviceGetAll]
CREATE PROCEDURE [dbo].[proc_EquipmentOtherDeviceGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		ot.AssetId,
		ot.OtherDeviceName,		--a.Title (alfanumérico) 
		ot.SwitchName,			--b.Switch (Inventario de switches) 
		s.SwitchSerialNumber,	--c.Switch: Serial number (num de serie del switch seleccionado) 
		s.MacAddress,			--d.Switch MAC Address (Mac address del switch seleccionado) 
		ot.PatchPanelName,		--e.Patch panel (Catálogo)
		ot.NodeName,			--f.Nodo (Catálogo) 
		ot.PortName,			--g.Puerto switch (Catálogo) 
		pl.PlantName,			--h.Planta (Catálogo) 
		ot.IdfName,				--i.IDF (Inventario) 
		ot.VlanName,			--j.VLAM (Inventario) 	
		a.AreaName				--k.VLAN:Area (Area del VLAN seleccionado)
	FROM OtherDevice ot
	INNER JOIN Switch s		ON ot.SwitchName = s.SwitchName
	INNER JOIN Plant pl		ON ot.PlantId = pl.PlantId
	INNER JOIN Vlan V		ON ot.VlanName = V.VlanName
	INNER JOIN Area A		ON v.AreaId  = A.AreaId
	Where ot.DeletedAt IS NULL
END
GO



