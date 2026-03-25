-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Actualizar computadora en el inventario
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentComputerUpdate]
    @AssetId VARCHAR(16),
    @SerialNumber NVARCHAR(100),
    @PcTypeName VARCHAR(50),
    @ModelName VARCHAR(50),
    @Ip VARCHAR(30),
    @OuName VARCHAR(16),
    @PlantId INT,
    @AreaId INT,
    @StationName VARCHAR(50),
    @PatchPanelName VARCHAR(50),
    @NodeName VARCHAR(50),
    @SwitchName VARCHAR(50),
    @PortName VARCHAR(20),
    @Comments NVARCHAR(300),
    @EnforcementOT BIT,
    @Apps NVARCHAR(300),
    @CreatedAt DATETIME
AS
BEGIN
    UPDATE [dbo].[Computer]
    SET 
        SerialNumber = @SerialNumber,
        PcTypeName = @PcTypeName,
        ModelName = @ModelName,
        Ip = @Ip,
        OuName = @OuName,
        PlantId = @PlantId,
        AreaId = @AreaId,
        StationName = @StationName,
        PatchPanelName = @PatchPanelName,
        NodeName = @NodeName,
        SwitchName = @SwitchName,
        PortName = @PortName,
        Comments = @Comments,
        EnforcementOT = @EnforcementOT,
        Apps = @Apps,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;

GO
