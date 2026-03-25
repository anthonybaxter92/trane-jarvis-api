using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class Cctv : AssetDTO
{
    public string CctvName { get; set; } = string.Empty;

    public string PatchPanelName { get; set; } = string.Empty;

	public string SwitchName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;

	public string PortName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
}
