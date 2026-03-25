namespace JARVIS.Shared.DTOs;

public class ScannerResponseDTO : AssetDTO
{
	public string PlantName { get; set; } = string.Empty;
	public string AreaName { get; set; } = string.Empty;
	public bool OnVti { get; set; }
	public string StationName { get; set; } = string.Empty;
	public string BrandName { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string ScannerSerialNumber { get; set; } = string.Empty;
	public bool OnComputer { get; set; }
	public string ServiceTag { get; set; } = string.Empty;
	public bool Config { get; set; }
}
