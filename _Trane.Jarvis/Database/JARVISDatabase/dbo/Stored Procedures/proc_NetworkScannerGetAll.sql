-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/Feb/2025
-- Description:	Obtiene lista de Scanner de Device
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkScannerGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		s.AssetId,
		p.PlantName,
		a.AreaName,
		s.OnVti,
		s.StationName,
		s.BrandName,
		s.ModelName,
		s.ScannerSerialNumber,
		s.OnComputer,
		s.ServiceTag,
		s.Config
	FROM Scanner s
	INNER JOIN Plant p ON s.PlantId = p.PlantId
	INNER JOIN Area a ON s.AreaId = a.AreaId
	WHERE s.DeletedAt IS NULL
END
GO
