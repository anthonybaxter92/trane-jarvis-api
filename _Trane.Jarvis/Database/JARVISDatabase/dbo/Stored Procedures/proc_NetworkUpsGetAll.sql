-- =============================================
-- Author:		Cesar Llanes
-- Create date: 14/Feb/2025
-- Description:	Obtiene lista de Ups de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkUpsGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		u.AssetId,
		u.UpsTitle,
		u.ModelName,
		u.UpsSerialNumber,
		u.IdfName,
		'' AliasName,
		u.[Ip],
		u.SwitchName,
		s.SwitchSerialNumber,
		u.PortName,
		u.Coments
	FROM Ups u
	JOIN Idf i ON u.IdfName = i.IdfName
	JOIN SwitcH S ON u.SwitchName = s.SwitchName
	Where u.DeletedAt IS NULL

END;
GO
