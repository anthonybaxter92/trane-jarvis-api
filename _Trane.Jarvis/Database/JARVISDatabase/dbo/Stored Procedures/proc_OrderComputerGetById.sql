-- =============================================
-- Author:      Angel Miranda
-- Create date: 24/Feb/2025
-- Description: Obtiene una orden de compra de computadora por OrderId
-- =============================================
CREATE PROCEDURE [dbo].[proc_OrderComputerGetById]
    @OrderId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        OrderId,
        OrderDate,
        Request,
        Quantity,
        PcTypeName,
        UnitCost,
        TotalCost,
        ReplacedAssetTag,
        Eta,
        Comments,
        Po,
        CreatedAt,
        UpdatedAt
    FROM OrderComputer
    WHERE OrderId = @OrderId
      AND DeletedAt IS NULL;
END;
GO
