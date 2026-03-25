-- =============================================
-- Author:		Cesar Llanes
-- Create date: 14/Feb/2025
-- Description:	Obtiene lista de AccessPoint de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkAccessPointGetAll]
AS
BEGIN
	SET NOCOUNT ON;

		SELECT 
		ap.AssetId,
		ap.AccessPointName,--a. Title (Nalfanumérico)
		p.PlantName,--b.Planta (Catálogo)
		ap.Ip,--c. IP (Numérico) 
		ap.ModelName,--d. Modelo (Catálogo) – Modelo AP
		ap.AccessPointSerialNumber,--e. AP serial number (Escaneable) 
		ap.MacAddress,--f. Mac Address(Numérico)
		ap.PatchPanelName,--g. Patch panel (Catálogo) 
		ap.NodeName,--h. Nodo(Catálogo) 
		ap.SwitchName,--i. Switch (Inventario switches)  
		s.SwitchSerialNumber,--j. Switch serial number (depende del switch selccionado)
		ap.PortName,--k. Puerto( Catálogo de puertos) 
		ap.IdfName,--l. IDF (Inventario IDF) 
		'' AliasName,--m. IDFs Alias (Depende del IDF seleccionado) 
		ap.CreatedAt
	FROM AccessPoint ap
	INNER JOIN Plant p ON ap.PlantId = p.PlantId
	INNER JOIN Switch s ON ap.SwitchName = s.SwitchName
	INNER JOIN Idf i ON ap.IdfName = i.IdfName
	WHERE ap.DeletedAt IS NULL
END
GO

