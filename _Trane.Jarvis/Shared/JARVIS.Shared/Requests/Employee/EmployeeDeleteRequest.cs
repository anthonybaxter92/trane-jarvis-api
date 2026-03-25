namespace JARVIS.Shared.Requests.Employee;

/// <summary>
/// EmployeeDeleteRequest
/// </summary>
public class EmployeeDeleteRequest
{
    /// <summary>
    /// EmployeeId
    /// </summary>
    public int EmployeeId { get; set; }

	/// <summary>
	/// DeletedAt
	/// </summary>
	public DateTime? DeletedAt  { get; set; }
}
