using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{

    /// <summary>
    /// UserByTokenRequest
    /// </summary>
    public class UserByTokenRequest
    {

        /// <summary>
        /// AccessToken
        /// </summary>
        public string AccessToken { get; set; } = string.Empty;
    }
}
