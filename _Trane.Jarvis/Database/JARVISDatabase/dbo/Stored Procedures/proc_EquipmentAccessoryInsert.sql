-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/Feb/2025
-- Description:	Inserta nuevo registro a MobileLine de device
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentAccessoryInsert]
(
    @AssetId			VARCHAR(16),
    @InvoiceNumber		VARCHAR(255),
    @InvoiceDate		DATETIME,
    @AccessorySerialNumber VARCHAR(255),
	@BrandName			VARCHAR(50),
    @ProviderName		VARCHAR(50),
    @ArticleId			INT,
    @ModelName			VARCHAR(50),
	@Cpo				VARCHAR(50),
	@CpoRitm			VARCHAR(50),
	@RemissionRitm		VARCHAR(20),
	@RITMReceivedDate	DATETIME,
    @CreatedAt          DATETIME
)
AS
BEGIN
	
    INSERT INTO Accessory (AssetId, InvoiceNumber, InvoiceDate, AccessorySerialNumber, BrandName, ProviderName, ArticleId, ModelName,Cpo, CpoRitm,RemissionRitm,  RITMReceivedDate,  CreatedAt, UpdatedAt, DeletedAt) 
	VALUES(@AssetId, @InvoiceNumber, @InvoiceDate, @AccessorySerialNumber, @BrandName, @ProviderName, @ArticleId, @ModelName, @Cpo, @CpoRitm, @RemissionRitm, @RITMReceivedDate, @CreatedAt, GETDATE(), NULL);

END
GO