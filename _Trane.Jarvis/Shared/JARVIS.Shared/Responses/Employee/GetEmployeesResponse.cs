using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Responses.Employee
{
    /// <summary>
    /// GetEmployeesResponse
    /// </summary>
    public class GetEmployeesResponse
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

    }
}
