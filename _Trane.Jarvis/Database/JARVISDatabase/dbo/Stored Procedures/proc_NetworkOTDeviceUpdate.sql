-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Actualiza un registro existente de OTDevice
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkOTDeviceUpdate]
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

    UPDATE dbo.OTDevice
    SET 
        OTDeviceName = @OTDeviceName,
        SwitchName = @SwitchName,
        PatchPanelName = @PatchPanelName,
        NodeName = @NodeName,
        PortName = @PortName,
        PlantId = @PlantId,
        IdfName = @IdfName,
        VlanName = @VlanName,
        UpdatedAt = @CreatedAt -- Actualiza UpdatedAt con el valor de CreatedAt
    WHERE AssetId = @AssetId;
END;
GO
