CREATE PROCEDURE [dbo].[proc_EquipmentAccessoryGetAll]
AS

BEGIN
    SET NOCOUNT ON;
    SELECT 
	   AC.AssetId, AC.InvoiceNumber, AC.InvoiceDate, AC.AccessorySerialNumber, AC.ProviderName, a.ArticleName, AC.ModelName
    FROM 
        Accessory AC
    INNER JOIN Article A ON AC.ArticleId = a.ArticleId
    WHERE AC.DeletedAt IS NULL
END
GO
