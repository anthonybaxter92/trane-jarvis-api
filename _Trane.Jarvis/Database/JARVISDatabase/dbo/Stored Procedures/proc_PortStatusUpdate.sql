CREATE PROCEDURE [dbo].[proc_PortStatusUpdate]
    @SwitchId VARCHAR(16),
    @PortName VARCHAR(50),
    @PortStatus VARCHAR(50)
AS
BEGIN
    UPDATE Port
    SET PortStatus = @PortStatus, UpdatedAt = GETDATE()
    WHERE SwitchId = @SwitchId AND PortName = @PortName;

END
GO