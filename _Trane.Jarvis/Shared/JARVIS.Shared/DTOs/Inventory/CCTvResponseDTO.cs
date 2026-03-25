namespace JARVIS.Shared.DTOs;

public class CCTvResponseDTO: AssetDTO
{
	public string CCTvName { get; set; } = string.Empty;
	public string PatchPanelName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string SwitchSerialNumber { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
	public string AliasName { get; set; } = string.Empty;
}
