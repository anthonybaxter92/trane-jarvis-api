using JARVIS.Domain.Ports;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Order.Behaviours
{
    /// <summary>
    /// IOrderCommandBehaviour
    /// </summary>
    public interface IOrderCommandBehaviour
    {
        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        Task<string> Execute(OrderCommandRequest request, IUnitOfWork unitOfWork);
    }
}
