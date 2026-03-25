-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/Feb/2025
-- Description:	Obtiene lista de MobileLine de Device
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentMobileLineGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		ml.AssetId,
		ml.LineNumber,
		ml.SIM,
		ml.StartDate,
		ml.EndDate,
		ml.CarrierName,
		ml.Plans,
		ml.MonthlyRent,
		ml.Comments,
		ml.StatusName
	FROM MobileLine ml
	WHERE ml.DeletedAt	IS NULL
END
GO