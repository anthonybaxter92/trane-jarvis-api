-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/02/2025
-- Description:	Agregar nuevo regostro al Scanner de Device
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkScannerInsert]
@AssetId        VARCHAR(16),
	@PlantId		INT,
    @AreaId			INT,
    @OnVti			BIT,
    @StationName	NVARCHAR(100),
    @BrandName		VARCHAR(50),
    @ModelName		VARCHAR(50),
	@ScannerSerialNumber NVARCHAR(100),
	@OnComputer		BIT,
	@ServiceTag		NVARCHAR(100),
	@Config			BIT,
    @CreatedAt DATETIME
AS
BEGIN
    INSERT INTO dbo.Scanner (AssetId,  PlantId,AreaId,OnVti,StationName,BrandName,ModelName,ScannerSerialNumber,OnComputer,ServiceTag,Config, DeletedAt, CreatedAt)
    VALUES (@AssetId, @PlantId, @AreaId, @OnVti, @StationName, @BrandName, @ModelName, @ScannerSerialNumber, @OnComputer, @ServiceTag, @Config, NULL, @CreatedAt);

END
GO