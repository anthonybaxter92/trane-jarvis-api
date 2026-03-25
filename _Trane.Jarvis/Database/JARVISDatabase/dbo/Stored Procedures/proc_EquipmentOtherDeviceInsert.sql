-- =============================================
-- Author:		Cesar Llanes
-- Create date: 17/Feb/2025
-- Description:	Agregar registro nuevo de OtherDevice de Equipment
-- =============================================
CREATE PROCEDURE dbo.proc_EquipmentOtherDeviceInsert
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

    INSERT INTO OtherDevice (AssetId, OtherDeviceName, SwitchName, PatchPanelName, NodeName, PortName, PlantId, IdfName, VlanName, CreatedAt, UpdatedAt)
    VALUES (@AssetId, @OtherDeviceName, @SwitchName, @PatchPanelName, @NodeName, @PortName, @PlantId, @IdfName, @VlanName,@CreatedAt,@CreatedAt);
END


