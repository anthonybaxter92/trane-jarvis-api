CREATE PROCEDURE proc_EquipmentServiceAccountGetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        AssetId,
        Title,
        Owner,
        LastPassword,
        PlantId,
        Quantity
    FROM ServiceAccount
    WHERE DeletedAt IS NULL
END;
