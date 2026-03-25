-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Actualiza un orden de compra de computadora
-- =============================================
CREATE PROCEDURE proc_OrderComputerUpdate
    @OrderId INT,
    @OrderDate DATE,
    @Request NVARCHAR(100),
    @Quantity INT,
    @PcTypeName VARCHAR(50),
    @UnitCost DECIMAL(10,2),
    @TotalCost DECIMAL(10,2),
    @ReplacedAssetTag NVARCHAR(50) = NULL,
    @Eta DATE,
    @Comments NVARCHAR(300),
    @Po NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE OrderComputer
    SET
        OrderDate = @OrderDate,
        Request = @Request,
        Quantity = @Quantity,
        PcTypeName = @PcTypeName,
        UnitCost = @UnitCost,
        TotalCost = @TotalCost,
        ReplacedAssetTag = @ReplacedAssetTag,
        Eta = @Eta,
        Comments = @Comments,
        Po = @Po,
        UpdatedAt = GETDATE()
    WHERE
        OrderId = @OrderId;
END;
