-- =============================================
-- Author:      Antonio Báez
-- Create date: 02/Mar/2025
-- Description: .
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
    WHERE (o.DeletedAt IS NULL OR oc.DeletedAt IS NULL);
END;
GO
