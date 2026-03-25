-- =============================================
-- Author:		Cesar Llanes
-- Create date: 15/02/2025
-- Description:	Actualiza un registro en Ups de redes
-- =============================================
CREATE PROCEDURE proc_NetworkUpsInsert
    @AssetId VARCHAR(16),
    @UpsTitle NVARCHAR(100),
    @ModelName NVARCHAR(100),
    @UpsSerialNumber NVARCHAR(100),
    @IdfName NVARCHAR(100),
    @Ip NVARCHAR(100),
    @SwitchName NVARCHAR(100),
    @PortName NVARCHAR(50),
    @Coments NVARCHAR(400),
    @CreatedAt DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Ups (AssetId, UpsTitle, ModelName, UpsSerialNumber, IdfName, Ip, SwitchName, PortName, Coments, CreatedAt, DeletedAt)
    VALUES (@AssetId, @UpsTitle, @ModelName, @UpsSerialNumber, @IdfName, @Ip, @SwitchName, @PortName, @Coments, @CreatedAt, NULL);
END;
