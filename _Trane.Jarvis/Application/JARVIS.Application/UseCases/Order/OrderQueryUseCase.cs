using JARVIS.Application.Ports;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases
{
    /// <summary>
    /// OrderQueryUseCase
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="unitOfWork"></param>
    public class OrderQueryUseCase(ILoggerService logger, IUnitOfWork unitOfWork) : IOrderQuery
    {
        private readonly ILoggerService _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ResponseList<OrderAccessoryDTO>> OrderAccessoryGetAll()
        {
            ResponseList<OrderAccessoryDTO> response = new();
            List<OrderAccessoryDTO> list = new();

            try
            {
                list = await _unitOfWork.OrderRepository.OrderAccessoryGetAllAsync();
                response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), list);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener datos del dashboard: {ex.Message}", ex);
                response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
            }

            return response;
        }

        public async Task<ResponseT<OrderAccessoryDTO>> OrderAccessoryGetById(int id)
        {
            ResponseT<OrderAccessoryDTO> response = new();

            try
            {
                // Obtener la orden por ID desde el repositorio
                var order = await _unitOfWork.OrderRepository.OrderAccessoryGetByIdAsync(id);

                if (order != null)
                {
                    response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), order);
                }
                else
                {
                    response.update(StatusCodes.Status404NotFound, $"No se encontró la orden con el ID: {id}", null);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener la orden por ID {id}: {ex.Message}", ex);
                response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + " " + ex.Message, null);
            }

            return response;
        }

        public async Task<ResponseList<OrderComputerDTO>> OrderComputerGetAll()
        {
            ResponseList<OrderComputerDTO> response = new();
            List<OrderComputerDTO> list = new();

            try
            {
                list = await _unitOfWork.OrderRepository.OrderComputerGetAllAsync();
                response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), list);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener datos del dashboard: {ex.Message}", ex);
                response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
            }

            return response;
        }

        public async Task<ResponseT<OrderComputerDTO>> OrderComputerGetById(int id)
        {
            ResponseT<OrderComputerDTO> response = new();

            try
            {
                // Obtener la orden por ID desde el repositorio
                var order = await _unitOfWork.OrderRepository.OrderComputerGetByIdAsync(id);

                if (order != null)
                {
                    response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), order);
                }
                else
                {
                    response.update(StatusCodes.Status404NotFound, $"No se encontró la orden con el ID: {id}", null);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener la orden por ID {id}: {ex.Message}", ex);
                response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + " " + ex.Message, null);
            }

            return response;
        }



    }
}
