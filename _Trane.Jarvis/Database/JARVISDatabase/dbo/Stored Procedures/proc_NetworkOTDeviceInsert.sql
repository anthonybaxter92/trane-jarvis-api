CREATE PROCEDURE proc_NetworkOTDeviceInsert
    @AssetId        VARCHAR(100),
    @OTDeviceName   NVARCHAR(100),
    @SwitchName     VARCHAR(50),
    @PatchPanelName VARCHAR(50),
    @NodeName       VARCHAR(50),
	@PortName       VARCHAR(50),
    @PlantId        INT,
    @IdfName        VARCHAR(50),
    @VlanName       VARCHAR(50),
    @CreatedAt      DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO OTDevice (AssetId, OTDeviceName, SwitchName, PatchPanelName, NodeName, PortName, PlantId, IdfName, VlanName, CreatedAt, UpdatedAt) 
    VALUES (@AssetId, @OTDeviceName, @SwitchName, @PatchPanelName, @NodeName, @PortName, @PlantId, @IdfName, @VlanName, @CreatedAt,@CreatedAt);

END
GO