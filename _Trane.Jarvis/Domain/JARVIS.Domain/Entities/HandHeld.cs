using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class HandHeld :AssetDTO
{
	public string DeviceName { get; set; } = string.Empty;
	public string StatusName { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string HandHeldSerialNumber { get; set; } = string.Empty;
	public int PlantId { get; set; }
	public int AreaId { get; set; }
	public bool Soti { get; set; }
}
