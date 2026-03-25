-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/Feb/2025
-- Description:	Inserta nuevo registro a PadLock de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkPadLockInsert]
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

	INSERT INTO PadLock (AssetId, PadLockName,Code1,Code2,Code3,IdfName,DeletedAt, CreatedAT)
	VALUES (@AssetId, @PadLockName,@Code1,@Code2,@Code3,@IdfName,NULL, @CreatedAt)

END
GO
