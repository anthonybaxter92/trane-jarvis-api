-- =============================================
-- Author:		Cesar Llanes
-- Create date: 17/Feb/2025
-- Description:	Obtiene lista de HandHeld de redes
-- =============================================
CREATE PROCEDURE proc_EquipmentHandHeldsInsert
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

    INSERT INTO HandHeld (AssetId, DeviceName, StatusName, ModelName, HandHeldSerialNumber, PlantId, AreaId, Soti, CreatedAt)
    VALUES (@AssetId, @DeviceName, @StatusName, @ModelName, @HandHeldSerialNumber, @PlantId, @AreaId, @Soti, @CreatedAt);
END
GO