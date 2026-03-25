-- =============================================
-- Author:        Angel Miranda
-- Create date:   15/Feb/2025
-- Description:   Obtiene una orden de computadora por OrderId
-- =============================================
CREATE PROCEDURE [dbo].[proc_GetComputerOrderById]
    @OrderId INT
AS
BEGIN
    SET NOCOUNT ON;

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
    WHERE OrderComputerId = @OrderId;
END
GO
