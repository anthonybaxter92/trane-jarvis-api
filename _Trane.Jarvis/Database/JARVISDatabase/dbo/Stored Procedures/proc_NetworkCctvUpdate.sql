-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Actualiza un registro de CCTV
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkCctvUpdate]
    @AssetId VARCHAR(16),
    @CctvName NVARCHAR(255),
    @PatchPanelName NVARCHAR(255),
    @NodeName VARCHAR(20),
    @SwitchName NVARCHAR(255),
    @PortName VARCHAR(20),
    @IdfName NVARCHAR(255),
    @CreatedAt DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Cctv
    SET 
        CctvName = @CctvName,
        PatchPanelName = @PatchPanelName,
        NodeName = @NodeName,
        SwitchName = @SwitchName,
        PortName = @PortName,
        IdfName = @IdfName,
        UpdatedAt = @CreatedAt -- Se actualiza UpdatedAt con el valor de CreatedAt
    WHERE AssetId = @AssetId;
END;
GO
