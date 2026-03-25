-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Inserta datos de la orden de compra para computadora
-- =============================================
CREATE PROCEDURE proc_OrderComputerInsert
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
    @Po NVARCHAR(100) = NULL,
    @CreatedAt DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO OrderComputer (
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
    )
    VALUES (
        @OrderId,
        @OrderDate,
        @Request,
        @Quantity,
        @PcTypeName,
        @UnitCost,
        @TotalCost,
        @ReplacedAssetTag,
        @Eta,
        @Comments,
        @Po,
        @CreatedAt,
        @CreatedAt
    );
END;
