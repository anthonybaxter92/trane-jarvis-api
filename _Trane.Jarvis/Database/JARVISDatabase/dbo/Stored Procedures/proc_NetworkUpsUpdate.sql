-- =============================================
-- Author:		Angel Miranda
-- Create date: 15/02/2025
-- Description:	Actualiza un registro en Ups de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkUpsUpdate]
    @AssetId            VARCHAR(16),
    @UpsTitle           NVARCHAR(100),
    @ModelName          NVARCHAR(100),
    @UpsSerialNumber    NVARCHAR(100),
    @IdfName            NVARCHAR(100),
    @Ip                 NVARCHAR(100),
    @SwitchName         NVARCHAR(100),
    @PortName           NVARCHAR(50),
    @Coments            NVARCHAR(400),
    @CreatedAt          DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Ups
    SET 
        UpsTitle = @UpsTitle,
        ModelName = @ModelName,
        UpsSerialNumber = @UpsSerialNumber,
        IdfName = @IdfName,
        Ip = @Ip,
        SwitchName = @SwitchName,
        PortName = @PortName,
        Coments = @Coments,
        UpdatedAt = @CreatedAt
    WHERE AssetId = @AssetId;
END;
GO
