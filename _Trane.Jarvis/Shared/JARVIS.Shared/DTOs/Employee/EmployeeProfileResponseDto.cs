using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs;
/// <summary>
/// EmployeeProfileResponseDto
/// </summary>
public class EmployeeProfileResponseDto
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
    /// 
    public string Email { get; set; } = string.Empty;

    /// <summary>
    ///Position
    /// </summary>
    public string Position { get; set; } = string.Empty;

    /// <summary>
    /// CreateDate
    /// </summary>
    public string CreateDate { get; set; } = string.Empty;

    /// <summary>
    /// Role
    /// </summary>
    public string Role { get; set; } = string.Empty;
}
