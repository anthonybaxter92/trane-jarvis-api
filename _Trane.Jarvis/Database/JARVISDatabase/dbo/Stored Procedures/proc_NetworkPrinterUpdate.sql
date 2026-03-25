-- =============================================
-- Author:		Angel Miranda
-- Create date: 13/Feb/2025
-- Description:	Actualiza un registro en Printer de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkPrinterUpdate]
	@AssetId		VARCHAR(16),
	@PlantId		INT,
	@AreaId			INT,
	@StationName	NVARCHAR(100),
	@BrandName		VARCHAR(50),
	@ModelName		VARCHAR(50),
	@SerialNumber	NVARCHAR(100),
	@NodeName		NVARCHAR(100),
	@IpAddress		NVARCHAR(100),
	@SwitchName		VARCHAR(50),
	@PortName		VARCHAR(50),
	@IdfName		VARCHAR(50),
	@Dpi			NVARCHAR(100),
	@Cutter			BIT,
	@CUPS			NVARCHAR(100),
	@PrinterName	NVARCHAR(100),
	@ConComputerST	NVARCHAR(100),
	@Config			NVARCHAR(100),
	@Verify			BIT,
	@DateVerify		DATE,
	@Interface		NVARCHAR(100),
	@MaintenancePolicy	BIT,
	@CreatedAt		DATETIME
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE Printer
	SET 
		PlantId = @PlantId,
		AreaId = @AreaId,
		StationName = @StationName,
		BrandName = @BrandName,
		ModelName = @ModelName,
		SerialNumber = @SerialNumber,
		NodeName = @NodeName,
		IpAddress = @IpAddress,
		SwitchName = @SwitchName,
		PortName = @PortName,
		IdfName = @IdfName,
		Dpi = @Dpi,
		Cutter = @Cutter,
		CUPS = @CUPS,
		PrinterName = @PrinterName,
		ConComputerST = @ConComputerST,
		Config = @Config,
		Verify = @Verify,
		DateVerify = @DateVerify,
		Interface = @Interface,
		MaintenancePolicy = @MaintenancePolicy,
		UpdatedAt = @CreatedAt
	WHERE AssetId = @AssetId;
END;
GO
