using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;

namespace JARVIS.Management.Application.Ports
{
    /// <summary>
    /// IEmployeeAuth
    /// </summary>
    public interface IEmployeeGetById
    {
		/// <summary>
		/// EmployeeGetByIdAsync
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		Task<ResponseT<EmployeeGetByIdResponse>> EmployeeGetByIdAsync(EmployeeGetByIdRequest request);
    }
}
