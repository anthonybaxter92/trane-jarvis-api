CREATE PROCEDURE [dbo].[proc_GetAllComputersOrders]
AS
BEGIN
    SELECT 
        OrderComputerId,
        OrderDate,
        Request,
        Amount,
        TypePcId,
        UnitCost,
        TotalCost,
        ReplacementAttachment,
        Eta,
        Comments,
        Po,
        Status
    FROM ComputerOrder
    WHERE DeletedAt IS NULL
END;