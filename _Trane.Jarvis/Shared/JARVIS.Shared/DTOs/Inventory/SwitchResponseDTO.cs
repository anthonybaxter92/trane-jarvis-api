using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs;

public class SwitchResponseDTO
{
	public string SwitchName { get; set; } = string.Empty;
	public string PlantName { get; set; } = string.Empty;
	public string PcTypeName { get; set; } = string.Empty;
	public string SwitchSerialNumber { get; set; } = string.Empty;
	public string IpAddress { get; set; } = string.Empty;
	public string MacAddress { get; set; } = string.Empty;
	public string Core { get; set; } = string.Empty;
	public string VlanName { get; set; } = string.Empty;
	public string IdfName { get; set; } = string.Empty;
	public string AliasName { get; set; } = string.Empty;
	public string? Ap { get; set; } // Puede ser nulo
	public int? PortsNumber { get; set; } // Puede ser nulo
	public int? DamagedPorts { get; set; } // Puede ser nulo
	public string? Comments { get; set; } // Puede ser nulo

	public List<SwitchPortsDTO> PortsDetails { get; set; } = new List<SwitchPortsDTO>();

}

public class SwitchPortsDTO
{
    public List<AvailablePortsDTO> AvailablePorts { get; set; }

    public List<PortDTO> UsedPorts { get; set; }
    public List<PortDTO> DamagedPorts { get; set; }
}
public class PortDTO
{
	public string PortName { get; set; }

}
public class AvailablePortsDTO 
{
    public string PortName { get; set; }

    //public string VlanName { get; set; }

    //public string AreaName { get; set; }

}