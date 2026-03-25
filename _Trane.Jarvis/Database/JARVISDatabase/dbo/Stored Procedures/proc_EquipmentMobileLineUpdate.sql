-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/Feb/2025
-- Description:	Actualiza registro a MobileLine de device
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentMobileLineUpdate]
	@AssetId VARCHAR(16),
	@LineNumber VARCHAR(16),
	@SIM NVARCHAR(50),
	@StartDate DATE,
	@EndDate DATE,
	@CarrierName VARCHAR(20),
	@Plans NVARCHAR(50),
	@MonthlyRent DECIMAL(10,2),
	@Comments NVARCHAR(200),
	@StatusName VARCHAR(20),
	@CreatedAt DATETIME
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE MobileLine
	SET 
		SIM = @SIM,
		LineNumber = @LineNumber,
		StartDate = @StartDate,
		EndDate = @EndDate,
		CarrierName = @CarrierName,
		Plans = @Plans,
		MonthlyRent = @MonthlyRent,
		Comments = @Comments,
		StatusName = @StatusName,
		UpdatedAt = @CreatedAt
	WHERE AssetId = @AssetId 
END;

GO
