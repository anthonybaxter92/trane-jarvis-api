-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/Feb/2025
-- Description:	Actualiza un registro en PadLock de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkPadLockUpdate]
	@AssetId VARCHAR(16),
	@PadLockName NVARCHAR(100),
	@Code1		NVARCHAR(50),
	@Code2		NVARCHAR(50),
	@Code3		NVARCHAR(50),
	@IdfName	VARCHAR(50),
	@CreatedAt  DATETIME
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE PadLock
	SET 
		PadLockName = @PadLockName,
		Code1 = @Code1,
		Code2 = @Code2,
		Code3 = @Code3,
		IdfName = @IdfName,
		UpdatedAt = @CreatedAt
	WHERE AssetId = @AssetId;
END
GO
