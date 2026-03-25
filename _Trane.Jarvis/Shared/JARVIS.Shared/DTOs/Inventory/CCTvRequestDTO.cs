namespace JARVIS.Shared.DTOs;

public class CCTvRequestDTO
{
	public int CCTvId { get; set; }
	public string CCTvName { get; set; } = string.Empty;
	public string PatchPanelName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public int PortId { get; set; }
	public string IdfName { get; set; } = string.Empty;
}
