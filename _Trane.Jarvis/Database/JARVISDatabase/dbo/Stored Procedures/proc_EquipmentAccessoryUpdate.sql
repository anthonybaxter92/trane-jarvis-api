-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/Feb/2025
-- Description:	Actualiza registro a Accessory de device
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentAccessoryUpdate]
(
    @AssetId VARCHAR(16),
    @InvoiceNumber VARCHAR(255),
    @InvoiceDate DATETIME,
    @AccessorySerialNumber VARCHAR(255),
    @BrandName VARCHAR(50),
    @ProviderName VARCHAR(50),
    @ArticleId INT,
    @ModelName VARCHAR(50),
    @Cpo VARCHAR(50),
    @CpoRitm VARCHAR(50),
    @RemissionRitm VARCHAR(20),
    @RITMReceivedDate DATETIME,
    @CreatedAt DATETIME
)
AS
BEGIN
    UPDATE Accessory
    SET 
        InvoiceNumber = @InvoiceNumber,
        InvoiceDate = @InvoiceDate,
        AccessorySerialNumber = @AccessorySerialNumber,
        BrandName = @BrandName,
        ProviderName = @ProviderName,
        ArticleId = @ArticleId,
        ModelName = @ModelName,
        Cpo = @Cpo,
        CpoRitm = @CpoRitm,
        RemissionRitm = @RemissionRitm,
        RITMReceivedDate = @RITMReceivedDate,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;

GO
