-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Actualiza un celular
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentCellphoneUpdate]
	@AssetId VARCHAR(16),
	@BrandName VARCHAR(50),
    @ModelName VARCHAR(50),
    @Capacity INT,
    @SerialNumber NVARCHAR(50),
    @Imei NVARCHAR(50),
    @WarrantyEndDate DATE,
    @Comments NVARCHAR(400),
    @CreatedAt DATETIME
AS
BEGIN
    UPDATE Cellphone
    SET 
        BrandName = @BrandName,
        ModelName = @ModelName,
        Capacity = @Capacity,
        SerialNumber = @SerialNumber,
        Imei = @Imei,
        WarrantyEndDate = @WarrantyEndDate,
        Comments = @Comments,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;

GO
