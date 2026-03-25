CREATE PROCEDURE [dbo].[proc_AssetPortsDelete]
	@ChildAssetId VARCHAR(16)
AS 
BEGIN
    DECLARE @OldPortName VARCHAR(50), @OldSwitchId VARCHAR(16);

    -- Obtener el puerto actual antes de eliminarlo
    SELECT @OldPortName = PortName, @OldSwitchId = SwitchId
    FROM AssetPorts
    WHERE ChildAssetId = @ChildAssetId;

    -- Eliminar la relación en AssetPorts
    DELETE FROM AssetPorts WHERE ChildAssetId = @ChildAssetId;

    -- Si se encontró un puerto, actualizar su estado a "Disponible"
    IF @OldPortName IS NOT NULL
    BEGIN
        UPDATE Port
        SET PortStatus = 'Disponible', UpdatedAt = GETDATE()
        WHERE PortName = @OldPortName AND SwitchId = @OldSwitchId;
    END
END
GO