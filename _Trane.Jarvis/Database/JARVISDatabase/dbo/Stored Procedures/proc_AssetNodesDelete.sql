CREATE PROCEDURE [dbo].[proc_AssetNodesDelete]
	@ChildAssetId VARCHAR(16)
AS
BEGIN
    DECLARE @OldNodeName VARCHAR(50), @OldPatchPanelId VARCHAR(16);

    -- Obtener el nodo actual antes de eliminarlo
    SELECT @OldNodeName = NodeName, @OldPatchPanelId = PatchPanelId
    FROM AssetNodes
    WHERE ChildAssetId = @ChildAssetId;

    -- Eliminar la relación en AssetNodes
    DELETE FROM AssetNodes WHERE ChildAssetId = @ChildAssetId;

    -- Si se encontró un nodo, actualizar su estado a "Disponible"
    IF @OldNodeName IS NOT NULL
    BEGIN
        UPDATE Node
        SET NodeStatus = 'Disponible', UpdatedAt = GETDATE()
        WHERE NodeName = @OldNodeName AND PatchPanelId = @OldPatchPanelId;
    END
END
GO