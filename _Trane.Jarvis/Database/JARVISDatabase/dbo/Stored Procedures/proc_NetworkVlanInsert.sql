-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Genera un nuevo asset
-- =============================================
CREATE PROCEDURE proc_NetworkVlanInsert
    @AssetId VARCHAR(16),
    @VlanName NVARCHAR(100),
    @IpScope NVARCHAR(100),
    @AreaId INT,
    @FixedRange NVARCHAR(100),
    @DynamicRange NVARCHAR(100),
    @Mask NVARCHAR(100),
    @Gateway NVARCHAR(255),
    @CreatedAt DATETIME

AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO dbo.[Vlan] (
        AssetId,
        VlanName,
        IpScope,
        AreaId,
        FixedRange,
        DynamicRange,
        Mask,
        Gateway,
        DeletedAt,
        CreatedAt
    )
    VALUES (
        @AssetId,
        @VlanName,
        @IpScope,
        @AreaId,
        @FixedRange,
        @DynamicRange,
        @Mask,
        @Gateway,        
        null,
        @CreatedAt
    );
END;
GO
