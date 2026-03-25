-- =============================================
-- Author:		Angel Miranda
-- Create date: 17/Feb/2025
-- Description:	Actualiza un registro de OtherDevice de Equipment
-- =============================================
CREATE PROCEDURE dbo.proc_EquipmentOtherDeviceUpdate
    @AssetId VARCHAR(16),
    @OtherDeviceName NVARCHAR(100),
    @SwitchName     VARCHAR(50),
    @PatchPanelName VARCHAR(50),
    @NodeName       VARCHAR(50),
    @PortName       VARCHAR(50),
    @PlantId        INT,
    @IdfName        VARCHAR(50),
    @VlanName       VARCHAR(50),
	@CreatedAt		DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE OtherDevice
    SET 
        OtherDeviceName = @OtherDeviceName,
        SwitchName = @SwitchName,
        PatchPanelName = @PatchPanelName,
        NodeName = @NodeName,
        PortName = @PortName,
        PlantId = @PlantId,
        IdfName = @IdfName,
        VlanName = @VlanName,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END
GO
