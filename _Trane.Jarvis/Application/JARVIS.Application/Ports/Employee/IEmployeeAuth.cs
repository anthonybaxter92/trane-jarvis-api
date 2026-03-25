using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;

namespace JARVIS.Management.Application.Ports
{
    /// <summary>
    /// IEmployeeAuth
    /// </summary>
    public interface IEmployeeAuth
    {
		/// <summary>
		/// Authenticate
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
        Task<ResponseT<EmployeeAuthResponse>> AuthenticateAsync(EmployeeAuthRequest request);
    }
}
