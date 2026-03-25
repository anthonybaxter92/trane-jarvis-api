using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.Ports
{
    /// <summary>
    /// IGetDashboard
    /// </summary>
    public interface IGetDashboard
    {
        /// <summary>
        /// GetDashboardAsync
        /// </summary>
        /// <returns></returns>
        Task<ResponseT<DashboardResponse>> GetDashboardAsync();
    }
}
