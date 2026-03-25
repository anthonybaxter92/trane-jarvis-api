using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Responses.Employee;

namespace JARVIS.Application.Ports.Employee;

/// <summary>
/// IEmployeeDelete
/// </summary>
public interface IEmployeeDelete
{
	/// <summary>
	/// EmployeeDelete
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	Task<ResponseT<EmployeeDeleteResponse>> EmployeeDelete(EmployeeDeleteRequest request);

}
