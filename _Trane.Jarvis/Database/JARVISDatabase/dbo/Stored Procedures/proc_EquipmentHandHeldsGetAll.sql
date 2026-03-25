-- =============================================
-- Author:		Cesar Llanes
-- Create date: 17/Feb/2025
-- Description:	Obtiene lista de HandHeld de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentHandHeldsGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		hh.AssetId,
		hh.DeviceName,
		hh.StatusName,
		hh.ModelName,
		hh.HandHeldSerialNumber,
		p.PlantName,
		a.AreaName,
		hh.Soti,
		hh.CreatedAt
	FROM HandHeld hh
	INNER JOIN Plant p ON hh.PlantId = p.PlantId
	INNER JOIN Area a ON hh.AreaId = a.AreaId
	WHERE hh.DeletedAt IS NULL
END
GO