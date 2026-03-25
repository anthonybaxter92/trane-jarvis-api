-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Actualiza un asset existente de Kronos
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkKronosUpdate]
    @AssetId            VARCHAR(16),
    @KronosTitle        NVARCHAR(100),
    @Ip                 NVARCHAR(100),
    @PlantId            INT,
    @AreaId             INT,
    @PatchPanelName     VARCHAR(50),
    @NodeName           VARCHAR(50),
    @SwitchName         VARCHAR(50),
    @PortName           VARCHAR(50),
    @IdfName            VARCHAR(50),
    @CreatedAt           DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Kronos
    SET 
        KronosTitle = @KronosTitle,
        Ip = @Ip,
        PlantId = @PlantId,
        AreaId = @AreaId,
        PatchPanelName = @PatchPanelName,
        NodeName = @NodeName,
        SwitchName = @SwitchName,
        PortName = @PortName,
        IdfName = @IdfName,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;
GO
