namespace JARVIS.Shared.DTOs;

public class ComputerDTO : AssetDTO
{
    public string SerialNumber { get; set; } = string.Empty;
	public string PcTypeName { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string Ip { get; set; } = string.Empty;
	public string OuName { get; set; } = string.Empty;
	public int PlantId { get; set; }

    public string PlantName { get; set; } = string.Empty;
	public int AreaId { get; set; }

    public string AreaName { get; set; } = string.Empty;
	public string StationName { get; set; } = string.Empty;
	public string PatchPanelName { get; set; } = string.Empty;
	public string NodeName { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string Comments { get; set; } = string.Empty;
	public bool EnforcementOT { get; set; }
    public string Apps { get; set; } = string.Empty;

	/// <summary>
	/// AssetId del swtich
	/// </summary>
	public string SwitchId { get; set; } = string.Empty;
		/// <summary>
		/// AssetId del PatchPanel
		/// </summary>
		public string PatchPanelId { get; set; } = string.Empty;
	}
