namespace JARVIS.Shared.Responses;

/// <summary>
/// EmployeeCreateResponse
/// </summary>
public class EmployeeCreateResponse
{
	/// <summary>
	/// EmployeeId
	/// </summary>
	public int EmployeeId { get; set; }
	/// <summary>
	/// Username
	/// </summary>
	public string Username { get; set; } = string.Empty;
	/// <summary>
	/// EmployeeName
	/// </summary>
	public string EmployeeName { get; set; } = string.Empty;
	/// <summary>
	/// Surname
	/// </summary>
	public string Surname { get; set; } = string.Empty;
	/// <summary>
	/// Email
	/// </summary>
	public string Email { get; set; } = string.Empty;
	/// <summary>
	/// Position
	/// </summary>
	public string Position { get; set; } = string.Empty;

	/// <summary>
	/// RoleId
	/// </summary>
	public int RoleId { get; set; }

	/// <summary>
	/// DeletedAt
	/// </summary>
	public DateTime? DeletedAt { get; set; }

}
