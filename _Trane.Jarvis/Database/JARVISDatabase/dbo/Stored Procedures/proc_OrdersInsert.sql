-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Genera una nueva orden de compra
-- =============================================
CREATE PROCEDURE [dbo].[proc_OrdersInsert]
	@OrderType VARCHAR(50),
	@OrderStatus VARCHAR(50),
	@CreatedBy VARCHAR(50),
	@CreatedAt DATETIME
AS
BEGIN


	INSERT INTO Orders (OrderType, OrderStatus, CreatedBy, CreatedAt, UpdatedAt) VALUES (@OrderType, @OrderStatus, @CreatedBy, @CreatedAt, @CreatedAt)

	SELECT SCOPE_IDENTITY() OrderId

END 