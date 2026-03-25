CREATE PROCEDURE proc_RitmInsert
    @OrderId INT,
    @RitmName NVARCHAR(100),
    @StatusRitm BIT
AS
BEGIN
    INSERT INTO Ritm (OrderId, RitmName, StatusRitm)
    VALUES (@OrderId, @RitmName, @StatusRitm) ;
END;
GO

