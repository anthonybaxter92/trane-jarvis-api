-- =============================================
-- Author:		Cesar Llanes
-- Create date: 13/Feb/2025
-- Description:	Obtiene lista de PadLock de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkPadLockGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		pl.AssetId
		, pl.PadLockName
		, Pl.Code1 
		, pl.Code2
		, pl.Code3
		, p.PlantName
		, i.IdfName
		, i.AliasName
	FROM PadLock pl
	INNER JOIN Idf i	ON pl.IdfName  = i.IdfName
	INNER JOIN Plant p	ON i.PlantId = p.PlantId
	WHERE pl.DeletedAt IS NULL

END
GO