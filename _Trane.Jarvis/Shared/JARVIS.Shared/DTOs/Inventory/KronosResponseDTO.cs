namespace JARVIS.Shared.DTOs;

public class KronosResponseDTO : AssetDTO
{
	public string KronosTitle { get; set; } = string.Empty;
	public string Ip { get; set; } = string.Empty;
	public string PlantName { get; set; } = string.Empty;
	public string AreaName { get; set; } = string.Empty;
	public string PatchPanelName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string SwitchSerialNumber { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
	public string AliasName { get; set; } = string.Empty;
}
