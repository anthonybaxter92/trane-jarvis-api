using JARVIS.Shared.DTOs;

namespace JARVIS.Shared.Responses;

/// <summary>
/// EmployeesResponse
/// </summary>
public class EmployeeProfileResponse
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
	/// Email
	/// </summary>
	/// 
	public string Email { get; set; } = string.Empty;
	/// <summary>
	/// Name
	/// </summary>
	public string Name { get; set; } = string.Empty;
	/// <summary>
	/// Surname
	/// </summary>
	public string Surname { get; set; } = string.Empty;
	/// <summary>
	///Position
	/// </summary>
	public string Position { get; set; } = string.Empty;

	/// <summary>
	/// Role
	/// </summary>
	public RoleDTO Role { get; set; } = new();


}
