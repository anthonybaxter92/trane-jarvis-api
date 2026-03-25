-- =============================================
-- Author:		Cesar Llanes
-- Create date: 14/Feb/2025
-- Description:	Obtiene lista de Idf de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkIdfGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		i.IdfName,
		I.AliasName,
		pl.PlantName,
		p.padlockName
		--p.padlockName +'#'+Code1+'#'+Code2+'#'+Code3 AS padlockName --PODRIA SER ASI
	FROM idf i
	INNER JOIN Plant pl ON i.PlantId = pl.PlantId
	INNER JOIN PadLock p ON i.IdfName = p.IdfName
	Where i.DeletedAt IS NULL

END;
GO