-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/02/2025
-- Description:	Actualiza un registro en Scanner de Device
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkScannerUpdate]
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
    @CreatedAt		DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Scanner
    SET 
        PlantId = @PlantId,
        AreaId = @AreaId,
        OnVti = @OnVti,
        StationName = @StationName,
        BrandName = @BrandName,
        ModelName = @ModelName,
        ScannerSerialNumber = @ScannerSerialNumber,
        OnComputer = @OnComputer,
        ServiceTag = @ServiceTag,
        Config = @Config,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;
GO
