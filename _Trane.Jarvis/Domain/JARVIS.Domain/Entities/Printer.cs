using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class Printer : AssetDTO
{
	public int PlantId { get; set; } 
	public int AreaId { get; set; }
	public string StationName { get; set; } = string.Empty;
	public string BrandName { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string SerialNumber { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string IpAddress { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
	public string Dpi { get; set; } = string.Empty;
	public bool Cutter { get; set; } 
	public string CUPS { get; set; } = string.Empty;
	public string PrinterName { get; set; } = string.Empty;
	public string ConComputerST { get; set; } = string.Empty;
	public string Config { get; set; } = string.Empty;
	public bool Verify { get; set; }
	public DateTime DateVerify { get; set; }
	public string Interface { get; set; } = string.Empty;
	public bool MaintenancePolicy { get; set; }

}




public class AssetPort
{

    public string SwitchId { get; set; }
    public string ChildAssetId { get; set; }
    public string PortName { get; set; }
}

public class AssetNode
{

    public string PatchPanelId { get; set; }
    public string ChildAssetId { get; set; }
    public string NodeName { get; set; }
}