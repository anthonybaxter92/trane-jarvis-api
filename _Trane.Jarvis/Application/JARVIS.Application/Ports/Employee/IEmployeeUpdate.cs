using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Employee;

namespace JARVIS.Application.Ports.Employee;

/// <summary>
/// IEmployeeUpdate
/// </summary>
public interface IEmployeeUpdate
{
	/// <summary>
	/// EmployeeUpdate
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	Task<ResponseT<EmployeeUpdateResponse>> EmployeeUpdate(EmployeeUpdateRequest request);

}
