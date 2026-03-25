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
    public class CreatingOrderAccessoryStrategy(IValidator<SaveOrderAccessoryRequest> validator) : IOrderCommandBehaviour
    {
        /// <summary>
        /// _validator
        /// </summary>
        private readonly IValidator<SaveOrderAccessoryRequest> _validator = validator;

        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task<string> Execute(OrderCommandRequest request, IUnitOfWork unitOfWork)
        {
            var orderToSave = JsonSerializer.Deserialize<SaveOrderAccessoryRequest>(JsonSerializer.Serialize(request.OrderData))!;

            // Ejecutar la validación utilizando FluentValidation
            var validationResult = await _validator.ValidateAsync(orderToSave);
            if (!validationResult.IsValid)
            {
                // Lanzar una excepción con los errores de validación
                throw new ValidationException(validationResult.Errors);
            }

            var accessoryEntity = new OrderAccessory
            {
                OrderId = request.OrderId,
                Applicant = orderToSave.Applicant,
                ApplicantUser = orderToSave.ApplicantUser,              
                DateRequested = orderToSave.DateRequested,
                Ritm = orderToSave.Ritm,
                RequestCoupa = orderToSave.RequestCoupa,
                ProviderName = orderToSave.ProviderName,
                ArticleId = orderToSave.ArticleId,
                Quantity = orderToSave.Quantity,
                UnitCost = orderToSave.UnitCost,
                TotalCost = orderToSave.TotalCost,
                Comments = orderToSave.Comments,
                Cpo = orderToSave.Cpo,
                CreatedAt = request.CreatedAt
            };



            await unitOfWork.OrderRepository.OrderAccessoryInsertAsync(accessoryEntity);

            return $"La orden de compra se ha registrado con {orderToSave.Quantity} computadoras.";
        }
    }
}
