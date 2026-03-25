namespace JARVIS.Shared.Requests;

/// <summary>
/// EmployeeAuthRequest
/// </summary>
public class EmployeeAuthRequest
{
    /// <summary>
    /// Email
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Password
    /// </summary>
    public string Password { get; set; } = string.Empty;

}
