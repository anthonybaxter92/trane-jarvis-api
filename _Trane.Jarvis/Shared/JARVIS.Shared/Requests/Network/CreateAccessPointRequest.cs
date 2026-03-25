namespace JARVIS.Shared.Requests.Network;

public class CreateAccessPointRequest 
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
	/// <summary>
	/// AssetId del swtich
	/// </summary>
	public string SwitchId { get; set; } = string.Empty;
	/// <summary>
	/// AssetId del PatchPanel
	/// </summary>
	public string PatchPanelId { get; set; } = string.Empty;
}
