namespace JARVIS.Shared.DTOs;

public class PrinterResponseDTO : AssetDTO
{
	public string PlantName { get; set; } = string.Empty;
	public string AreaName { get; set; } = string.Empty;
	public string StationName { get; set; } = string.Empty;
	public string BrandName { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string SerialNumber { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string IpAddress { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string SwitchSerialNumber { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
	public string AliasName { get; set; } = string.Empty;
	public string Dpi { get; set; } = string.Empty;
	public string Cutter { get; set; } = string.Empty;
	public string CUPS { get; set; } = string.Empty;
	public string PrinterName { get; set; } = string.Empty;
	public string ConComputerST { get; set; } = string.Empty;
	public string Config { get; set; } = string.Empty; 
	public bool Verify { get; set; } 
	public DateTime DateVerify { get; set; } 
	public string Interface { get; set; } = string.Empty;
	public bool MaintenancePolicy { get; set; } 

}
