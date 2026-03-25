-- =============================================
-- Author:		Cesar Llanes
-- Create date: 14/Feb/2025
-- Description:	Obtiene lista de Vlan de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkVlanGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		v.AssetId,
		v.VlanName,
		v.IpScope,
		a.AreaName,
		v.FixedRange,
		v.DynamicRange,
		v.Mask,
		v.Gateway
	FROM Vlan v
	INNER JOIN Area a ON v.AreaId = a.AreaId
	WHERE v.DeletedAt IS NULL

END;
GO
