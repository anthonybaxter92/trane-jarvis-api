-- =============================================
-- Author:		Angel Miranda
-- Create date: 12/Feb/2025
-- Description:	Actualiza un registro de ServiceAccount
-- =============================================
CREATE PROCEDURE proc_EquipmentServiceAccountInsert
    @AssetId        VARCHAR(16),
    @Title          NVARCHAR(100),
    @Owner          NVARCHAR(100),
    @LastPassword   NVARCHAR(100),
    @PlantId        INT,
    @Quantity       INT,
    @CreatedAt      DATETIME
AS
BEGIN
    INSERT INTO ServiceAccount (AssetId, Title, Owner, LastPassword, PlantId, Quantity, CreatedAt)
    VALUES (@AssetId, @Title, @Owner, @LastPassword, @PlantId, @Quantity, @CreatedAt);
END;
