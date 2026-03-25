-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Genera un nuevo asset
-- =============================================
CREATE PROCEDURE [dbo].[proc_AssetInsert]
@CreatedAt DATETIME,
@AssetTypeId INT,
@AssetStatus VARCHAR(20)

AS
BEGIN

    SET NOCOUNT ON;

    DECLARE @InsertedId INT;

    -- Insertar un nuevo registro y obtener el consecutivo generado
    INSERT INTO Asset (CreatedAt, AssetTypeId, AssetStatusName) VALUES (@CreatedAt, @AssetTypeId, @AssetStatus);

    SET @InsertedId = SCOPE_IDENTITY();

    -- Devolver el ConsecutiveId
    SELECT @InsertedId AS ConsecutiveId;

END