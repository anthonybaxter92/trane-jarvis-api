using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class Kronos : AssetDTO
{
	public string KronosTitle { get; set; } = string.Empty;
	public string Ip { get; set; } = string.Empty;
	public int PlantId { get; set; }
	public int AreaId { get; set; }
	public string PatchPanelName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
    public string SwitchSerialNumber { get; set; }

}