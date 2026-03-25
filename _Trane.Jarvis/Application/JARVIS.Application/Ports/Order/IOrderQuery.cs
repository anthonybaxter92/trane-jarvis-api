using JARVIS.Shared.DTOs;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.Ports
{
    /// <summary>
    /// IOrderQuery
    /// </summary>
    public interface IOrderQuery
    {
        Task<ResponseList<OrderComputerDTO>> OrderComputerGetAll();
        Task<ResponseT<OrderComputerDTO>> OrderComputerGetById(int id);
        Task<ResponseList<OrderAccessoryDTO>> OrderAccessoryGetAll();
        Task<ResponseT<OrderAccessoryDTO>> OrderAccessoryGetById(int id);
    }
}
