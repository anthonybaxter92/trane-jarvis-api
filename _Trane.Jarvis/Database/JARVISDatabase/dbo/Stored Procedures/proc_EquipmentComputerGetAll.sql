-- =============================================
-- Author:        Angel Miranda
-- Create date:   15/Feb/2025
-- Description:   Obtiene lista de computadoras de Equipment
-- =============================================
CREATE PROCEDURE [dbo].[proc_EquipmentComputerGetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.AssetId,
        c.SerialNumber,
        c.PcTypeName,
        c.ModelName,
        c.Ip,
        c.OuName,
        c.PlantId,
        p.PlantName,
        c.AreaId,
        a.AreaName,
        c.StationName,
        c.PatchPanelName,
        c.NodeName,
        c.SwitchName,
        c.PortName,
        c.Comments,
        c.EnforcementOT,
        c.Apps
    FROM Computer c
    INNER JOIN Plant p ON c.PlantId = p.PlantId
    INNER JOIN Area a ON c.AreaId = a.AreaId
    WHERE c.DeletedAt IS NULL;
END
GO
