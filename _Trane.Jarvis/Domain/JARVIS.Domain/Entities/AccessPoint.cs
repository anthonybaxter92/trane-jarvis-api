using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class AccessPoint : AssetDTO
{
	public string AccessPointName { get; set; } = string.Empty;
	public int PlantId { get; set; }
	public string Ip { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string AccessPointSerialNumber { get; set; } = string.Empty;
	public string MacAddress { get; set; } = string.Empty;
	public string PatchPanelName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
}
