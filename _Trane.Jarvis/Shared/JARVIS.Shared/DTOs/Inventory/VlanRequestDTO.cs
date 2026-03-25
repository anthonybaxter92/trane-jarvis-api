namespace JARVIS.Shared.DTOs;

public class VlanRequestDTO
{
	public int VlanId { get; set; }
	public string VlanTitle { get; set; } = string.Empty;
	public string IpScope { get; set; } = string.Empty;
	public int AreaId { get; set; } 
	public string FixedRange { get; set; } = string.Empty;
	public string DynamicRange { get; set; } = string.Empty;
	public string Mask { get; set; } = string.Empty;
	public string Gateway { get; set; } = string.Empty;
}
