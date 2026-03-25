-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Actualiza el assetId generado
-- =============================================
CREATE PROCEDURE [dbo].[proc_AssetSetAssetId]
	@ConsecutiveId INT,
	@AssetId VARCHAR(16)
AS
BEGIN

  UPDATE Asset
    SET AssetId = @AssetId
    WHERE ConsecutiveId = @ConsecutiveId;

END