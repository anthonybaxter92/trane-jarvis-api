-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Inserta un celular
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentCellphoneInsert]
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
    INSERT INTO Cellphone (AssetId, BrandName, ModelName, Capacity, SerialNumber, Imei, WarrantyEndDate, Comments, CreatedAt, Updatedat)
    VALUES (@AssetId, @BrandName, @ModelName, @Capacity, @SerialNumber, @Imei, @WarrantyEndDate, @Comments, @CreatedAt, @CreatedAt);
END;

GO