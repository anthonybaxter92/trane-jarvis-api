-- =============================================
-- Author:		Cesar Llanes
-- Create date: 14/Feb/2025
-- Description:	Obtiene lista de CCTv de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkCCTvGetAll]
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		c.AssetId,			--b. CCTV_ID
		--c.CCTvId,			--b. CCTV_ID
		c.CCTvName,			--a. Nombre 
		c.PatchPanelName,	--c. Patch panel (Catálogo) 
		c.NodeName,			--d. Nodo(Catálogo) 
		c.SwitchName,		--e. Switch (Inventario de switches) 
		s.SwitchSerialNumber,--f. Switch: Serial number (num de serie del switch seleccionado) 
		c.PortName,		--g. Puerto (Catálogo) 
		c.IdfName,			--h. IDF (Inventario) 
		i.AliasName,			--i. Alias (Área del IDF seleccionado) 
		c.CreatedAt
	FROM CCtv c
	INNER JOIN Switch s		ON c.SwitchName = s.SwitchName
	INNER JOIN Idf i		ON c.IdfName = i.IdfName
	Where c.DeletedAt IS NULL

END
GO