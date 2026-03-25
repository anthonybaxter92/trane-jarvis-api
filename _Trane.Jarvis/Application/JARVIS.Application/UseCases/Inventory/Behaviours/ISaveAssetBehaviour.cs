using JARVIS.Domain.Ports;
using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JARVIS.Shared.Requests;


namespace JARVIS.Application.UseCases.Inventory.Behaviours
{
    /// <summary>
    /// ISaveAssetBehaviour
    /// </summary>
    public interface ISaveAssetBehaviour
    {
        /// <summary>
        /// SaveAsset
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        Task SaveAsset(SaveAssetRequest request, IUnitOfWork unitOfWork);
    }
}
