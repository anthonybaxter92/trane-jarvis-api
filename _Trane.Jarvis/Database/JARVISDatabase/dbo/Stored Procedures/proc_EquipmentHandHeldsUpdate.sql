-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Actualizar HandHeld en el inventario
-- =============================================
CREATE PROCEDURE proc_EquipmentHandHeldsUpdate
    @AssetId    VARCHAR(16),
    @DeviceName NVARCHAR(100),
    @StatusName VARCHAR(50),
    @ModelName  VARCHAR(50),
    @HandHeldSerialNumber NVARCHAR(100),
    @PlantId    INT,
    @AreaId     INT,
    @Soti       BIT,
    @CreatedAt  DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE HandHeld
    SET 
        DeviceName = @DeviceName,
        StatusName = @StatusName,
        ModelName = @ModelName,
        HandHeldSerialNumber = @HandHeldSerialNumber,
        PlantId = @PlantId,
        AreaId = @AreaId,
        Soti = @Soti,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END

GO
