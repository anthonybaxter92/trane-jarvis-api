using JARVIS.Shared.DTOs;

namespace JARVIS.Shared.Responses;

public class EmployeeAuthResponse
{
    /// <summary>
    /// Username
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Fullname
    /// </summary>
    public string Fullname { get; set; } = string.Empty;

    /// <summary>
    /// Email
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    ///Roles
    /// </summary>
    public string RoleName { get; set; } = string.Empty;


    /// <summary>
    /// RoleDetails
    /// </summary>
    public RoleDTO RoleDetails { get; set; }


    /// <summary>
    /// AccessToken
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// RefreshToken
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

   
}
