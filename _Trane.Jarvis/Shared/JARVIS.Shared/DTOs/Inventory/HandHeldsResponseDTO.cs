namespace JARVIS.Shared.DTOs;

public class HandHeldsResponseDTO : AssetDTO
{
	public string DeviceName { get; set; } = string.Empty;
	public string StatusName { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string HandHeldSerialNumber { get; set; } = string.Empty;
	public string PlantName { get; set; } = string.Empty;
	public string AreaName { get; set; } = string.Empty;
	public bool Soti { get; set; }
}
