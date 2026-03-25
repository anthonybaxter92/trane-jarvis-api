using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities;

public class Vlan : AssetDTO
{
	public string VlanName { get; set; } = string.Empty;
	public string IpScope { get; set; } = string.Empty;
	public int AreaId { get; set; }
	public string FixedRange { get; set; } = string.Empty;
	public string DynamicRange { get; set; } = string.Empty;
	public string Mask { get; set; } = string.Empty;
	public string Gateway { get; set; } = string.Empty;
	public DateTime? DeletedAt { get; set; }
}
