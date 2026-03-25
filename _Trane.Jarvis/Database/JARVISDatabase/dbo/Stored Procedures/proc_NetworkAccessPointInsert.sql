-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/02/2025
-- Description:	Actualiza un registro en AccessPoint de redes
-- =============================================
CREATE PROCEDURE proc_NetworkAccessPointInsert
    @AssetId        VARCHAR(16),
    @AccessPointName NVARCHAR(100),
    @PlantId        INT,
    @Ip             NVARCHAR(100),
    @ModelName      VARCHAR(50),
    @AccessPointSerialNumber NVARCHAR(100),
    @MacAddress     NVARCHAR(100),
    @PatchPanelName VARCHAR(255),
    @NodeName       VARCHAR(50),
    @SwitchName     VARCHAR(50),
    @PortName       VARCHAR(20),
    @IdfName        VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO AccessPoint (
        AssetId,
        AccessPointName, 
        PlantId, 
        Ip, 
        ModelName, 
        AccessPointSerialNumber, 
        MacAddress, 
        PatchPanelName, 
        NodeName, 
        SwitchName, 
        PortName, 
        IdfName
    )
    VALUES (
        @AssetId,
        @AccessPointName, 
        @PlantId, 
        @Ip, 
        @ModelName, 
        @AccessPointSerialNumber, 
        @MacAddress, 
        @PatchPanelName, 
        @NodeName, 
        @SwitchName, 
        @PortName, 
        @IdfName
    );
END
GO
