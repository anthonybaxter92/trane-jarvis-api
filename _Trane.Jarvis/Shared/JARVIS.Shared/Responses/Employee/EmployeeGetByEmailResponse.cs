using JARVIS.Shared.DTOs;

namespace JARVIS.Shared.Responses;

/// <summary>
/// EmployeeGetByEmailResponse
/// </summary>
public class EmployeeGetByEmailResponse
{
	/// <summary>
	/// EmployeeId
	/// </summary>
	public int EmployeeId { get; set; }

	/// <summary>
	/// Username
	/// </summary>
	public string UserName { get; set; } = string.Empty;

	/// <summary>
	/// EmmployeeName
	/// </summary>
	public string EmployeeName { get; set; } = string.Empty;

	/// <summary>
	/// Surname
	/// </summary>
	public string Surname { get; set; } = string.Empty;

	/// <summary>
	/// Email
	/// </summary>
	/// 
	public string Email { get; set; } = string.Empty;

	/// <summary>
	///Position
	/// </summary>
	public string Position { get; set; } = string.Empty;

	/// <summary>
	///CreateDate
	/// </summary>
	public string CreateDate { get; set; } = string.Empty;

	/// <summary>
	/// Role
	/// </summary>
	public RoleDTO Role { get; set; } = new();


}
