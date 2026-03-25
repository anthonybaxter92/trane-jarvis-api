using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs;

/// <summary>
/// EmployeeInformationDTO
/// </summary>
public class EmployeeInformationDTO
    {
	/// <summary>
	/// EmployeeId
	/// </summary>
	public int EmployeeId { get; set; }
	/// <summary>
	/// EmployeeName
	/// </summary>
	public string EmployeeName { get; set; }= string.Empty;
	/// <summary>
	/// Surname
	/// </summary>
	public string Surname { get; set; }=string.Empty;
	/// <summary>
	/// Username
	/// </summary>
	public string Username { get; set; } = string.Empty;
	/// <summary>
	/// Email
	/// </summary>
	public string Email { get; set; } = string.Empty;
	/// <summary>
	/// Position
	/// </summary>
	public string Position { get; set; } = string.Empty;
	/// <summary>
	/// RoleDetails
	/// </summary>
	public string RoleDetails { get; set; } = string.Empty;

}
