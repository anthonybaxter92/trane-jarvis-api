-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/Feb/2025
-- Description:	Inserta nuevo registro a MobileLine de device
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentMobileLineInsert]
		@AssetId VARCHAR(16),
	@LineNumber		VARCHAR(16),
	@SIM			NVARCHAR(50),
	@StartDate		DATE,
	@EndDate		DATE,
	@CarrierName	VARCHAR(20),
	@Plans			NVARCHAR(50),
	@MonthlyRent	DECIMAL(10,2),
	@Comments		NVARCHAR(200),
	@StatusName		VARCHAR(20),
	@CreatedAt DATETIME
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO MobileLine (AssetId, LineNumber,	SIM,StartDate,EndDate,CarrierName,Plans,MonthlyRent,Comments,StatusName,CreatedAt)
	VALUES (@AssetId, @LineNumber,@SIM,@StartDate,@EndDate,@CarrierName,@Plans,@MonthlyRent,@Comments,@StatusName, @CreatedAt)

END
GO
