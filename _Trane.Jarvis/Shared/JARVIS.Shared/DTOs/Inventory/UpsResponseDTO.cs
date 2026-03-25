namespace JARVIS.Shared.DTOs;

public class UpsResponseDTO : AssetDTO
{
	public string UpsTitle { get; set; } = string.Empty;
	public string ModelName { get; set; } = string.Empty;
	public string UpsSerialNumber { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
	public string AliasName { get; set; } = string.Empty;
	public string Ip { get; set; } = string.Empty;
	public string SwitchName { get; set; } = string.Empty;
	public string SwitchSerialNumber { get; set; } = string.Empty;
	public string PortName { get; set; } = string.Empty;
	public string Coments { get; set; } = string.Empty;
}
