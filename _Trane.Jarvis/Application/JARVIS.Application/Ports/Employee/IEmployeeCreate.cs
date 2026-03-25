using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Employee;

namespace JARVIS.Application.Ports.Employee;

/// <summary>
/// IEmployeeCreate
/// </summary>
public interface IEmployeeCreate
{
	/// <summary>
	/// EmployeeCreate
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	Task<ResponseT<EmployeeCreateResponse>> EmployeeCreate(EmployeeCreateRequest request);

}
