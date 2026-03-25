using FluentValidation;
using JARVIS.Application.UseCases.Order.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Order.Strategies
{
    public class DeletingOrderComputerStrategy : IOrderCommandBehaviour
    {
        
        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task<string> Execute(OrderCommandRequest request, IUnitOfWork unitOfWork)
        {
            
          

            // Actualizar la orden de computadora
            await unitOfWork.OrderRepository.CancelOrderAsync(request.OrderId);

            return $"La orden de compra se ha actualizado.";
        }
    }
}
