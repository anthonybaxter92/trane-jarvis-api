-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Actualiza un registro existente en Vlan
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkVlanUpdate]
    @AssetId        VARCHAR(16),
    @VlanName       NVARCHAR(100),
    @IpScope        NVARCHAR(100),
    @AreaId         INT,
    @FixedRange     NVARCHAR(100),
    @DynamicRange   NVARCHAR(100),
    @Mask           NVARCHAR(100),
    @Gateway        NVARCHAR(255),
    @CreatedAt      DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.[Vlan]
    SET 
        VlanName = @VlanName,
        IpScope = @IpScope,
        AreaId = @AreaId,
        FixedRange = @FixedRange,
        DynamicRange = @DynamicRange,
        Mask = @Mask,
        Gateway = @Gateway,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;
GO
