namespace JARVIS.Shared.DTOs;

public class VlanResponseDTO : AssetDTO
{
	public string VlanTName { get; set; } = string.Empty;
	public string IpScope { get; set; } = string.Empty;
	public string AreaName { get; set; } = string.Empty;
	public string FixedRange { get; set; } = string.Empty;
	public string DynamicRange { get; set; } = string.Empty;
	public string Mask { get; set; } = string.Empty;
	public string Gateway { get; set; } = string.Empty;
}
