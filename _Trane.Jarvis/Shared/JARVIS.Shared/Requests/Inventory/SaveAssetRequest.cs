using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// AddAssetRequest
    /// </summary>
    public class SaveAssetRequest : AssetDTO
    {
        /// <summary>
        /// AssetType
        /// </summary>
        public AssetTypeEnum AssetType { get; set; }

        /// <summary>
        /// CommandType
        /// </summary>
        public CommandTypeEnum CommandType { get; set; }

        /// <summary>
        /// Asset
        /// </summary>
        public object Asset { get; set; }
    }
}
