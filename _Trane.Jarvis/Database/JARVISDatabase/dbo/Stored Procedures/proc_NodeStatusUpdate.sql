CREATE PROCEDURE [dbo].[proc_NodeStatusUpdate]
    @PatchPanelId VARCHAR(16),
    @NodeName VARCHAR(50),
    @NodeStatus VARCHAR(50)
AS
BEGIN
    UPDATE Node
    SET NodeStatus = @NodeStatus, UpdatedAt = GETDATE()
    WHERE PatchPanelId = @PatchPanelId AND NodeName = @NodeName;
END
GO
