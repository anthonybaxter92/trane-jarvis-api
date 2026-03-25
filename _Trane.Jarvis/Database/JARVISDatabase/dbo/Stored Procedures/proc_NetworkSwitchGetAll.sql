-- =============================================
-- Author:		Cesar Llanes
-- Create date: 12/Feb/2025
-- Description:	Obtiene lista de Switch de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkSwitchGetAll]
AS
BEGIN
	SET NOCOUNT ON;

SELECT DISTINCT
		s.AssetId,
		s.SwitchName,
		i.AliasName,
		i.IdfName,
		pt.PlantName,
		s.PcTypeName,
		s.SwitchSerialNumber,
		s.IpAddress,
		s.MacAddress,
		s.Core AS core,
		v.VlanName,
		s.Ap AS ap,
		s.PortsNumber,
		s.DamagedPorts,
		s.Coments
		,(
			SELECT 
				(
					(
						SELECT 
							n.PortName 
						FROM dbo.[Port] n
						WHERE n.SwitchId = s.AssetId
						AND p.PortStatus = 'Disponible'
						FOR JSON PATH
					)
				) AS availablePorts,
				(
					(
						SELECT 
							n.PortName 
						FROM dbo.[Port] n
						WHERE n.SwitchId = s.AssetId
						AND p.PortStatus = 'En Uso'
						FOR JSON PATH
					)
				) AS usedPorts,
				(
					(
						SELECT 
							n.PortName 
						FROM dbo.[Port] n
						WHERE n.SwitchId = s.AssetId
						AND p.PortStatus = 'Dañado'
						FOR JSON PATH
					)
				) AS damagedPorts
			FOR JSON PATH --, WITHOUT_ARRAY_WRAPPER
		) AS portsDetails
	FROM Switch s
	LEFT JOIN [Port] p on s.AssetId = p.SwitchId
	JOIN Idf i on i.AssetId = s.IdfId
	JOIN Plant pt on i.PlantId = pt.PlantId
	LEFT JOIN Vlan v ON p.VlanId = v.AssetId
	WHERE S.DeletedAt IS NULL

END
GO