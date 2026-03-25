using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;

namespace JARVIS.Management.Application.Ports;

/// <summary>
/// IEmployeeGetByEmail
/// </summary>
public interface IEmployeeGetByEmail
{
	/// <summary>
	/// EmployeeGetByEmail
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	Task<ResponseT<EmployeeGetByEmailResponse>> EmployeeGetByEmail(EmployeeGetByEmailRequest request);
}
