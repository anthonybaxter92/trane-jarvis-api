using FluentValidation;
using JARVIS.Application.UseCases.Order.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Order.Strategies
{
    /// <summary>
    /// CreatingOrderComputerStrategy
    /// </summary>
    /// <param name="validator"></param>
    public class CreatingOrderComputerStrategy(IValidator<SaveOrderComputerRequest> validator) : IOrderCommandBehaviour
    {
        /// <summary>
        /// _validator
        /// </summary>
        private readonly IValidator<SaveOrderComputerRequest> _validator = validator;

        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task<string> Execute(OrderCommandRequest request, IUnitOfWork unitOfWork)
        {
            var orderToSave = JsonSerializer.Deserialize<SaveOrderComputerRequest>(JsonSerializer.Serialize(request.OrderData))!;

            // Ejecutar la validación utilizando FluentValidation
            var validationResult = await _validator.ValidateAsync(orderToSave);
            if (!validationResult.IsValid)
            {
                // Lanzar una excepción con los errores de validación
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new OrderComputer
            {
                OrderId = request.OrderId,
                OrderDate = orderToSave.OrderDate,
                Request = orderToSave.Request,
                Quantity = orderToSave.Quantity,
                PcTypeName = orderToSave.PcTypeName,
                UnitCost = orderToSave.UnitCost,
                TotalCost = orderToSave.TotalCost,
                ReplacedAssetTag = orderToSave.ReplacedAssetTag,
                Eta = orderToSave.Eta,
                Comments = orderToSave.Comments,
                Po = orderToSave.Po,
                CreatedAt = request.CreatedAt
            };

            await unitOfWork.OrderRepository.AddOrderComputerAsync(entity, orderToSave.Ritm);
         
            return $"La orden de compra se ha registrado con {orderToSave.Quantity} computadoras.";
        }
    }
}
