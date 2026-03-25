-- =============================================
-- Author:		Cesar Llanes
-- Create date: 14/Feb/2025
-- Description:	Obtiene lista de Kronos de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkKronosGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		k.AssetId,
		k.KronosTitle,
		k.Ip,
		p.PlantName,
		a.AreaName,
		k.PatchPanelName,
		k.NodeName,
		k.SwitchName,
		s.SwitchSerialNumber,
		k.PortName,
		k.IdfName,
		i.AliasName
	FROM Kronos k
	INNER JOIN Plant p ON k.PlantId = p.PlantId
	INNER JOIN Area a ON k.AreaId = a.AreaId
	INNER JOIN Switch s ON k.SwitchName = s.SwitchName
	INNER JOIN Idf i ON k.IdfName = i.IdfName
	WHERE k.DeletedAt IS NULL 

END
GO