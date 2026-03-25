-- =============================================
-- Author:		Angel Miranda
-- Create date: 05/Feb/2025
-- Description:	Obtiene lista de celulares
-- =============================================
CREATE PROCEDURE dbo.proc_EquipmentCellphoneGetAll
AS
BEGIN
	SET NOCOUNT ON;
    SELECT 
		AssetId,
		BrandName,
		ModelName,
		Capacity,
		SerialNumber,
		Imei,
		WarrantyEndDate, 
		Comments
    FROM Cellphone c
	WHERE c.DeletedAt IS NULL
END
GO
