CREATE PROCEDURE [dbo].[proc_AssetPortsInsert]
	@SwitchId VARCHAR(16), 
	@ChildAssetId VARCHAR(16), 
	@PortName   VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO AssetPorts (SwitchId, ChildAssetId, PortName)
	VALUES (@SwitchId, @ChildAssetId, @PortName)

END
GO