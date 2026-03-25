-- =============================================
-- Author:      Antonio Báez
-- Create date: 02/Mar/2025
-- Description: Obtiene todas las órdenes de compra de computadoras condicionados a la ausencia del campo PO y que hayan sido capturas hace mas de 2 días.
-- =============================================
CREATE PROCEDURE [dbo].[proc_OrdersComputerWithNoPO]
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
    INNER JOIN Orders o on oc.OrderId = o.OrderId
    WHERE (((oc.Po LIKE '') OR (oc.Po IS NULL)) AND (DATEDIFF(Day, GETDATE(), oc.CreatedAt) >= 3)) AND (o.DeletedAt IS NULL OR oc.DeletedAt IS NULL);
END;
GO
