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
    public class UpdatingOrderComputerStrategy(IValidator<SaveOrderComputerRequest> validator) : IOrderCommandBehaviour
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
                OrderId = request.OrderId, // ID de la orden a actualizar
                OrderDate = orderToSave.OrderDate,
                Request = orderToSave.Request,
                Quantity = orderToSave.Quantity,
                PcTypeName = orderToSave.PcTypeName,
                UnitCost = orderToSave.UnitCost,
                TotalCost = orderToSave.TotalCost,
                ReplacedAssetTag = orderToSave.ReplacedAssetTag,
                Eta = orderToSave.Eta,
                Comments = orderToSave.Comments,
                Po = orderToSave.Po
                
            };

            // Actualizar la orden de computadora
            await unitOfWork.OrderRepository.UpdateOrderComputerAsync(entity, orderToSave.Ritm);

            return $"La orden de compra se ha actualizado.";
        }
    }
}
