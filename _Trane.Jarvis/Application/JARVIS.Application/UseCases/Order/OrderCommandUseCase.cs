using JARVIS.Application.Ports;
using JARVIS.Application.UseCases.Inventory;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases
{

    /// <summary>
    /// OrderCommandUseCase
    /// </summary>
    public class OrderCommandUseCase(ILoggerService logger, IUnitOfWork unitOfWork, IOrderStrategyFactory orderStrategyFactory) : IOrderCommand
    {
        /// <summary>
        /// _logger
        /// </summary>
        private readonly ILoggerService _logger = logger;

        /// <summary>
        /// _unitOfWork
        /// </summary>
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        /// <summary>
        /// _orderStrategyFactory
        /// </summary>
        private readonly IOrderStrategyFactory _orderStrategyFactory = orderStrategyFactory;


        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task<ResponseT<OrderDTO>> Execute(OrderCommandRequest request)
        {
            ResponseT<OrderDTO> response = new();
            try
            {
                //Si es creación se debe primero genera la orden de compra en la tabla padre Orders
                if (request.CommandType == CommandTypeEnum.Create)
                    request = await CreateOrder(request);


                // Se decide qué estrategia usar, basada en el tipo de orden y el tipo de comando
                var strategy = _orderStrategyFactory.CreateStrategy(request.OrderType, request.CommandType);

                // Ejecutar la estrategia seleccionada
                var resultMessage = await strategy.Execute(request, _unitOfWork);


                //Confiramr cambios
                await _unitOfWork.Commit();

                response.update(StatusCodes.Status200OK, resultMessage, new OrderDTO { OrderId = request.OrderId, CreatedAt = request.CreatedAt });
            }
            catch (Exception ex)
            {
                await _unitOfWork.Rollback();
                _logger.LogError($"Error al guardar nuevo registro: {ex.Message}", ex);
                response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
            }

            return response;
        }

        /// <summary>
        /// CreateOrder
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<OrderCommandRequest> CreateOrder(OrderCommandRequest request)
        {
            //Se establece estatus inicial de orden de compra;
            OrderStatusEnum orderStatus = OrderStatusEnum.Pending;

            //En el caso de crear orden
            // Se establece fecha de creación de la orden de compra
            request.CreatedAt = DateTime.Now;

            //Se crea orden de compra y se obtiene nuevo ordenId
            request.OrderId = await _unitOfWork.OrderRepository.GenerateNewOrderAsync(new Domain.Entities.Order
            {
                OrderType = EnumExtensions.GetDescription(request.OrderType),
                OrderStatus = EnumExtensions.GetDescription(orderStatus),
                CreatedBy = request.UserSession,
                CreatedAt = request.CreatedAt
            });

            return request;
        }

    }
}
