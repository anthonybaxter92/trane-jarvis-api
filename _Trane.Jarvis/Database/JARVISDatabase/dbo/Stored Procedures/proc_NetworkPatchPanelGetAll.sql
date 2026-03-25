-- =============================================
-- Author:		Cesar Llanes
-- Create date: 27/Feb/2025
-- Description:	Obtiene lista de PatchPanel con los nodos de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkPatchPanelGetAll]
AS
BEGIN
	SET NOCOUNT ON;

		SELECT DISTINCT
		pp.PatchPanelName,
		pl.PlantName,
		i.IdfName,
		(
			SELECT 
				(
					(
						SELECT 
							n.NodeName 
						FROM dbo.[Node] n
						WHERE n.PatchPanelId = pp.AssetId
						AND n.NodeStatus = 'En uso'
						FOR JSON PATH
					)
				) AS availableNodes,
				(
					(
						SELECT 
							n.NodeName 
						FROM dbo.[Node] n
						WHERE n.PatchPanelId = pp.AssetId
						AND n.NodeStatus = 'Disponible'
						FOR JSON PATH
					)
				) AS usedNodes,
				(
					(
						SELECT 
							n.NodeName 
						FROM dbo.[Node] n
						WHERE n.PatchPanelId = pp.AssetId
						AND n.NodeStatus = 'Dañado'
						FOR JSON PATH
					)
				) AS damagedNodes
			FOR JSON PATH --, WITHOUT_ARRAY_WRAPPER
		) AS nodesDetails
	FROM dbo.PatchPanel pp
	JOIN dbo.Idf i ON i.AssetId = pp.IdfId
	JOIN dbo.Plant pl ON pl.PlantId = pp.PlantId
	JOIN dbo.[Node] n ON n.PatchPanelId = pp.AssetId
	WHERE pp.DeletedAt IS NULL;

END
GO
