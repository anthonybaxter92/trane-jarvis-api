-- =============================================
-- Author:      Angel Miranda
-- Create date: 24/Feb/2025
-- Description: Obtiene todas las órdenes de compra de computadoras
-- =============================================
CREATE PROCEDURE [dbo].[proc_OrderComputerGetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        oc.OrderId,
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
        oc.CreatedAt,
        oc.UpdatedAt,
        o.OrderStatus Status
    FROM OrderComputer oc
    inner  join Orders o on oc.OrderId = o.OrderId
    WHERE (o.DeletedAt IS NULL or oc.DeletedAt IS NULL);
END;
GO
