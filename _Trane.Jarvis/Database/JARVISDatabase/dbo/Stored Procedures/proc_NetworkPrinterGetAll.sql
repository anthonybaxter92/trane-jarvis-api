-- =============================================
-- Author:		Cesar Llanes
-- Create date: 13/Feb/2025
-- Description:	Obtiene lista de Printer de redes
-- =============================================
CREATE PROCEDURE [dbo].[proc_NetworkPrinterGetAll]
AS
BEGIN
	SET NOCOUNT ON;


	SELECT 
		pl.AssetId
		, p.PlantName		--a .Planta (Catálogo) 
		, a.AreaName		--b. Área (Catálogo) 
		, pl.StationName	--c. Estación (Abierto) 
		, pl.BrandName		--d. Marca (Catálogo) 
		, pl.ModelName		--e. Modelo (Catálogo)  
		, pl.SerialNumber	--f. Numero de serie (Escaneable) de impresora
		, pl.NodeName		--g. Nodo (Alfanumérico) 
		, pl.IpAddress		--h. IP Address (Alfanumérico) antes numerico
		, pl.SwitchName		--i. Switch (Inventario) 
		, s.SwitchSerialNumber	--j. Switch: Serial number 
		, pl.PortName			--k. Puerto (Catálogo)
		, pl.IdfName			--l. IDF (Inventario) 
		, i.AliasName		--m. IDF:Alias (Alias del IDF seleccionado) 
		, pl.Dpi			--n. DPI (Alfanumérico) 
		, pl.Cutter			--o. Cutter (True/False) 
		, pl.CUPS			--p. CUPS Oracle (Alfanumérico) 
		, pl.PrinterName	--q. Printer name on Oracle (Alfanumérico) 
		, pl.ConComputerST	--r. Con computer (ST) (Alfanumérico) 
		, pl.Config			--s. Config (Alfanumérico) 
		, pl.Verify			--t. Verify (True/False) 
		, pl.DateVerify		--u. Date verify (Fecha) 
		, pl.Interface		--v. Interface (TCP/IP o USB) 
		, pl.MaintenancePolicy	--w. Poliza Mtto (True/False) 
	FROM Printer pl
	INNER JOIN Area a		ON pl.AreaId  = a.AreaId
	INNER JOIN Plant p		ON pl.PlantId = p.PlantId
	INNER JOIN Idf i		ON pl.IdfName = i.IdfName
	INNER JOIN Switch s		ON pl.SwitchName = s.SwitchName
	WHERE pl.DeletedAt IS NULL
END;
GO