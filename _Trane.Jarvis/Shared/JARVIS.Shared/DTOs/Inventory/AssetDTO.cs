using JARVIS.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    /// <summary>
    /// AssetDTO
    /// </summary>
    public class AssetDTO
    {
        /// <summary>
        /// AssetId
        /// </summary>
        public string AssetId { get; set; } = string.Empty;

        /// <summary>
        /// CreateAT
        /// </summary>
        public DateTime CreatedAt { get; set; }

    }

}
