using JARVIS.Domain.Entities;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Domain.Ports.Repositories
{
	/// <summary>
	/// IEmployeeRepository
	/// </summary>
	public interface IEmployeeRepository
    {
		/// <summary>
		/// EmployeeGetByEmailAsync
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		Task<EmployeeInformationDTO> EmployeeGetByEmailAsync(EmployeeGetByEmailRequest request);


		/// <summary>
		/// EmployeeUpdateAsync
		/// </summary>
		/// <param name="employeeRole"></param>
		/// <returns></returns>
		Task<EmployeeUpdateResponse> EmployeeUpdateAsync(EmployeeUpdateRequest employeeRole);

		/// <summary>
		/// EmployeeInsertAsync
		/// </summary>
		/// <param name="employee"></param>
		/// <returns></returns>
		Task<EmployeeCreateResponse> EmployeeInsertAsync(Employee employee);
        //Task GetRoleWithModulesAsync(int roleId);


        /// <summary>
        /// EmployeeGetAllAsync
        /// </summary>
        /// <returns></returns>
        Task<List<EmployeeDTO>> EmployeeGetAllAsync();

		/// <summary>
		/// EmployeeDeleteAsync
		/// </summary>
		/// <param name="employeeRole"></param>
		/// <returns></returns>
		Task<EmployeeDeleteResponse> EmployeeDeleteAsync(EmployeeDeleteRequest employeeRole);

		/// <summary>
		/// EmployeeGetByIdAsync
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		Task<EmployeeProfileResponseDto> EmployeeGetByIdAsync(int id);

		

	}
}
