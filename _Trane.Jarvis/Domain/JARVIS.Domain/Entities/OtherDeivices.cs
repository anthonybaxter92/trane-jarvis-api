using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class OtherDevice :AssetDTO
{
	public string OtherDeviceName { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string PatchPanelName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public int PlantId { get; set; }
	public string IdfName { get; set; } = string.Empty;
	public string VlanName { get; set; } = string.Empty;
}
