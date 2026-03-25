using JARVIS.Shared.Responses.Employee;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JARVIS.Shared.DTOs;

namespace JARVIS.Application.Ports
{
    /// <summary>
    /// IGetEmployees
    /// </summary>
    public interface IGetEmployees
    {
        /// <summary>
        /// GetEmployeesResponse
        /// </summary>
        /// <returns></returns>
        Task<ResponseList<EmployeeDTO>> GetEmployees();

    }
}
