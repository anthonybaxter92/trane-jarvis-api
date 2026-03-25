using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.Configuration
{
    /// <summary>
    /// JwtSettings
    /// </summary>
    public class JwtSettings
    {
        /// <summary>
        /// Secret
        /// </summary>
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// Issuer
        /// </summary>
        public string Issuer { get; set; } = string.Empty;

        /// <summary>
        /// Audience
        /// </summary>
        public string Audience { get; set; } = string.Empty;
    }
}
