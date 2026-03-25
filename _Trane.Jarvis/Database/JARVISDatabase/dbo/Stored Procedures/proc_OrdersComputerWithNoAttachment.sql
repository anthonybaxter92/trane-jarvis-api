-- =============================================
-- Author:      Antonio Báez
-- Create date: 02/Mar/2025
-- Description: Obtiene todas las órdenes de compra de computadoras condicionados a que una vez recibidos los equipos, no tener el Número de Anexo y que estas ordenes hayan sido capturas hace mas de 45 días.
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
    WHERE (((oc.ReplacedAssetTag LIKE '') OR (oc.Po IS NULL)) AND (o.OrderStatus LIKE 'Recibido') AND (DATEDIFF(Day, GETDATE(), oc.CreatedAt) > 45)) AND (o.DeletedAt IS NULL OR oc.DeletedAt IS NULL);
END;
GO
