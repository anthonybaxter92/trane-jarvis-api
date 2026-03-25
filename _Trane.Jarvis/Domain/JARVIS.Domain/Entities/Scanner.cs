using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class Scanner : AssetDTO
{
	public int PlantId { get; set; }
	public int AreaId { get; set; }
	public bool OnVti { get; set; }
	public string StationName { get; set; } = string.Empty;
	public string BrandName { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string ScannerSerialNumber { get; set; } = string.Empty;
	public bool OnComputer { get; set; }
	public string ServiceTag { get; set; } = string.Empty;
	public bool Config { get; set; }
}
