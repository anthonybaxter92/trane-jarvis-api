using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    /// <summary>
    /// RitmDto
    /// </summary>
    public class RitmDto
    {

        public int OrderId { get; set; }
        /// <summary>
        /// Ritm
        /// </summary>
        public string RitmName { get; set; } = string.Empty;

        /// <summary>
        /// StatusRitm
        /// </summary>
        public bool StatusRitm { get; set; }

    }
}
