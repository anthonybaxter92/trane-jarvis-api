CREATE PROCEDURE dbo.proc_AssetNodesInsert
	@PatchPanelId VARCHAR(16), 
	@ChildAssetId VARCHAR(16), 
	@NodeName   VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO AssetNodes (PatchPanelId, ChildAssetId, NodeName)
	VALUES (@PatchPanelId, @ChildAssetId, @NodeName)

END
GO