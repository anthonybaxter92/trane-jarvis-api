namespace JARVIS.Shared.DTOs;

public class AccessPointResponseDTO
{
	public string AssetId { get; set; }
	public string AccessPointTitle { get; set; } = string.Empty;
	public string PlantName { get; set; } = string.Empty;
	public string Ip { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string AccessPointSerialNumber { get; set; } = string.Empty;
	public string MacAddress { get; set; } = string.Empty;
	public string PatchPanelName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string SwitchSerialNumber { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
	public string AliasName { get; set; } = string.Empty;
}
