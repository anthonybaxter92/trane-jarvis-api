-- =============================================
-- Author:		Antonio Báez
-- Create date: 10/Feb/2025
-- Description:	Brings a list of a determinated catalog once specified by an identifier
-- =============================================
CREATE PROCEDURE dbo.GetCatalogs
(
    @category nvarchar(100) = NULL
)
AS
BEGIN
	SET NOCOUNT ON;
    
    SELECT AdquisitionMethodId,[Name],[Description],CreatedAt,UpdatedAt,DeletedAt
    FROM AdquisitionMethod
    
END;
GO