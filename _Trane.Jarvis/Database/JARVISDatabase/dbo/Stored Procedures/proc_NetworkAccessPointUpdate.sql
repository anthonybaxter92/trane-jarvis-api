-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Actualiza un registro en AccessPoint de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkAccessPointUpdate]
    @AssetId                    VARCHAR(16),
    @AccessPointName            NVARCHAR(100),
    @PlantId                    INT,
    @Ip                         NVARCHAR(100),
    @ModelName                  VARCHAR(50),
    @AccessPointSerialNumber    NVARCHAR(100),
    @MacAddress                 NVARCHAR(100),
    @PatchPanelName             VARCHAR(255),
    @NodeName                   VARCHAR(50),
    @SwitchName                 VARCHAR(50),
    @PortName                   VARCHAR(20),
    @IdfName                    VARCHAR(50),
    @CreatedAt                  DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE AccessPoint
    SET 
        AccessPointName = @AccessPointName,
        PlantId = @PlantId,
        Ip = @Ip,
        ModelName = @ModelName,
        AccessPointSerialNumber = @AccessPointSerialNumber,
        MacAddress = @MacAddress,
        PatchPanelName = @PatchPanelName,
        NodeName = @NodeName,
        SwitchName = @SwitchName,
        PortName = @PortName,
        IdfName = @IdfName,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;
GO
