using JARVIS.Domain.Entities;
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
    /// IOrderCommand
    /// </summary>
    public interface IOrderCommand
    {
        /// <summary>
        /// Create
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ResponseT<OrderDTO>> Execute(OrderCommandRequest request);

    }
}
