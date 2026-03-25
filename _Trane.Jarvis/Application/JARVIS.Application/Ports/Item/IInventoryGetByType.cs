using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.Ports
{
    public interface IInventoryGetByType
    {
        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="assetCategory"></param>
        /// <returns></returns>
        Task<ResponseList<DeviceResponseDTO>> Execute(AssetCategoryEnum assetCategory);
    }
}
