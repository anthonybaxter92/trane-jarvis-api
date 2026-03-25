-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Actualiza un registro de ServiceAccount
-- =============================================
CREATE PROCEDURE proc_EquipmentServiceAccountUpdate
    @AssetId        VARCHAR(16),
    @Title          NVARCHAR(100),
    @Owner          NVARCHAR(100),
    @LastPassword   NVARCHAR(100),
    @PlantId        INT,
    @Quantity       INT,
    @CreatedAt      DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE ServiceAccount
    SET 
        Title = @Title,
        Owner = @Owner,
        LastPassword = @LastPassword,
        PlantId = @PlantId,
        Quantity = @Quantity,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;
GO
