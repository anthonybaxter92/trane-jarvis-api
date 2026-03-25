using JARVIS.Domain.Ports;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.Ports
{
    /// <summary>
    /// ISaveAsset
    /// </summary>
    public interface ISaveAsset
    {
        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        Task<ResponseT<AssetDTO>> Execute(SaveAssetRequest asset, IUnitOfWork? unitOfWork = null);
    }
}
