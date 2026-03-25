-- =============================================
-- Author:		Antonio Báez
-- Create date: 16/Feb/2025
-- Description:	Insert a new item accessory request 
-- =============================================
-- Author:		Cesar Llanes
-- Modify date: 23/Feb/2025
-- Description:	se modifica estructura 
-- =============================================
CREATE PROCEDURE [proc_OrderAccessoryInsert]
(
    @OrderId             INT,
    @Applicant      VARCHAR(50),
    @ApplicantUser  VARCHAR(120),
    @DateRequested  DateTime,
    @Ritm           VARCHAR(20),
    @RequestCoupa   VARCHAR(100),
	@ProviderName   VARCHAR(50),
    @ArticleId      INT,
    @Quantity       INT,
    @UnitCost       DECIMAL(10,2),
    @TotalCost      DECIMAL(10,2),
    @Comments       NVARCHAR(255),
    @Cpo            VARCHAR(100),
    @CreatedAt      DATETIME
)
AS

BEGIN
   
    INSERT INTO dbo.OrderAccessory (OrderId,Applicant, ApplicantUser, DateRequested, Ritm, RequestCoupa, Quantity, UnitCost, TotalCost, Comments, Cpo, ProviderName, ArticleId, CreatedAt, UpdatedAt)
    VALUES (@OrderId, @Applicant, @ApplicantUser, GETDATE(), @Ritm, @RequestCoupa, @Quantity, @UnitCost, @TotalCost, @Comments, @Cpo, @ProviderName, @ArticleId, @CreatedAt, @CreatedAt);

END
GO