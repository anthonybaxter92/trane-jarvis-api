-- =============================================
-- Author:		Cesar Llanes
-- Create date: 13/Feb/2025
-- Description:	Inserta nuevo registro a Printer de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkPrinterInsert]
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

	INSERT INTO Printer (AssetId, PlantId,AreaId,StationName,BrandName,ModelName,SerialNumber,NodeName,IpAddress,SwitchName,PortName,IdfName,Dpi,Cutter,CUPS,PrinterName,ConComputerST,Config,Verify,DateVerify,Interface,MaintenancePolicy,DeletedAt, CreatedAt, UpdatedAt)
	SELECT @AssetId, @PlantId,@AreaId,@StationName,@BrandName,@ModelName,@SerialNumber,@NodeName,@IpAddress,@SwitchName,@PortName,@IdfName,@Dpi,@Cutter,@CUPS,@PrinterName,@ConComputerST,@Config,@Verify,@DateVerify,@Interface,@MaintenancePolicy,NULL, @CreatedAt, @CreatedAt

END;
GO
