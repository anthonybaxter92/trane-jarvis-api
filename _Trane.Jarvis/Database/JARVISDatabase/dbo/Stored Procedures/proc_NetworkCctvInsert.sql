CREATE PROCEDURE proc_NetworkCctvInsert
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

    INSERT INTO Cctv (AssetId, CctvName, PatchPanelName, NodeName, SwitchName, PortName, IdfName, CreatedAt)
    VALUES (@AssetId, @CctvName, @PatchPanelName, @NodeName, @SwitchName, @PortName, @IdfName, @CreatedAt);
END
GO
