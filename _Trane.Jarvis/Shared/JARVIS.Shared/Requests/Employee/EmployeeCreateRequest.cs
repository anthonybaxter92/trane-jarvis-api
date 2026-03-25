namespace JARVIS.Shared.Requests.Employee;

/// <summary>
/// EmployeeCreateRequest
/// </summary>
public class EmployeeCreateRequest
{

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

    public int RoleId { get; set; }
}
