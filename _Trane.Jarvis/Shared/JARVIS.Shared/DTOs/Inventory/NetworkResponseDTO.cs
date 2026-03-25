using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs;

/// <summary>
/// NetworkResponseDTO
/// </summary>
public class NetworkResponseDTO
{
	public int SwitchId { get; set; }
	public string Title { get; set; } = string.Empty;
	public string PlantName { get; set; } = string.Empty;
	public string PcTypeName { get; set; } = string.Empty;
	public string SerialNumber { get; set; } = string.Empty;
	public string IpAddress { get; set; } = string.Empty;
	public string MacAddress { get; set; } = string.Empty;
	public string Core { get; set; } = string.Empty;
	public string VlanTitle { get; set; } = string.Empty;
	public string IdfTitle { get; set; } = string.Empty;
	public string AliasName { get; set; } = string.Empty;
	public string? Ap { get; set; } // Puede ser nulo
	public int? PortsNumber { get; set; } // Puede ser nulo
	public int? DamagedPorts { get; set; } // Puede ser nulo
	public string? Coments { get; set; } // Puede ser nulo
}
