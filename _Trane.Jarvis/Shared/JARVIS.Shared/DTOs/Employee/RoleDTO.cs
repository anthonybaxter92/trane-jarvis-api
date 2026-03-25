using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs;
/// <summary>
///RoleDTO
/// </summary>
public class RoleDTO
{
	public int RoleId { get; set; }
	public string RoleName { get; set; } = string.Empty;
	public List<ModuleDTO> Modules { get; set; } = new List<ModuleDTO>();

}
