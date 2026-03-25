using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// RefreshUserTokenRequest
    /// </summary>
    public class RefreshUserTokenRequest
    {
        /// <summary>
        /// RefreshToken
        /// </summary>
        public string RefreshToken { get; set; } = string.Empty;


        /// <summary>
        /// AccessToken
        /// </summary>
        public string AccessToken { get; set; } = string.Empty;
    }
}
