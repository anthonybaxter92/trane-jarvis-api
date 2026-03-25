-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Agregar una nueva computadora como asset al inventario
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentComputerInsert]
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
    INSERT INTO [dbo].[Computer] (
        AssetId,
        SerialNumber,
        PcTypeName,
        ModelName,
        Ip,
        OuName,
        PlantId,
        AreaId,
        StationName,
        PatchPanelName,
        NodeName,
        SwitchName,
        PortName,
        Comments,
        EnforcementOT,
        Apps,
        CreatedAt,
        UpdatedAt
    )
    VALUES (
        @AssetId,
        @SerialNumber,
        @PcTypeName,
        @ModelName,
        @Ip,
        @OuName,
        @PlantId,
        @AreaId,
        @StationName,
        @PatchPanelName,
        @NodeName,
        @SwitchName,
        @PortName,
        @Comments,
        @EnforcementOT,
        @Apps,
        @CreatedAt,
        @CreatedAt
    );
END
