-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Obtiene lista de tipos de asset para equipo y redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_AssetTypeGetAll]
	@CategoryName VARCHAR(50)
AS
BEGIN

	SELECT AssetTypeId, AssetTypeName FROM AssetType WHERE CategoryName = @CategoryName
END