
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace JARVIS.Management.Application.Ports
{
    /// <summary>
    /// ICreateUser
    /// </summary>
    public interface ICreateUser
    {
        /// <summary>
        /// CreateUserAsync
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task CreateUserAsync(User user);
    }
}
