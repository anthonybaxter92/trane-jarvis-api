-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Genera un nuevo asset de kronos
-- =============================================
CREATE PROCEDURE proc_NetworkKronosInsert
    @AssetId            VARCHAR(16),
    @KronosTitle         NVARCHAR(100),
    @Ip                  NVARCHAR(100),
    @PlantId             INT,
    @AreaId              INT,
    @PatchPanelName      VARCHAR(50),
    @NodeName            VARCHAR(50),
    @SwitchName          VARCHAR(50),
    @PortName            VARCHAR(50),
    @IdfName             VARCHAR(50),
    @CreatedAt           DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Kronos (
        AssetId, 
        KronosTitle, 
        Ip, 
        PlantId, 
        AreaId, 
        PatchPanelName, 
        NodeName, 
        SwitchName, 
        PortName, 
        IdfName, 
        CreatedAT, 
        UpdatedAT, 
        DeletedAt
    )
    VALUES (
        @AssetId, 
        @KronosTitle, 
        @Ip, 
        @PlantId, 
        @AreaId, 
        @PatchPanelName, 
        @NodeName, 
        @SwitchName, 
        @PortName, 
        @IdfName, 
        @CreatedAt, 
        NULL, 
        NULL
    );
END;
