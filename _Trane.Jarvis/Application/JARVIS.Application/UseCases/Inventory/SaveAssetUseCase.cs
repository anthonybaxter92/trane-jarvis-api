using FluentValidation;
using JARVIS.Application.Ports;
using JARVIS.Application.UseCases.Inventory;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Application.UseCases.Inventory.Strategies;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.DirectoryServices.Protocols;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases
{

    /// <summary>
    /// SaveAssetUseCase
    /// </summary>
    public class SaveAssetUseCase(ILoggerService logger, IUnitOfWork unitOfWork, IAssetStrategyFactory assetStrategyFactory) : ISaveAsset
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
        /// _assetStrategyFactory
        /// </summary>
        private readonly IAssetStrategyFactory _assetStrategyFactory = assetStrategyFactory;


        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task<ResponseT<AssetDTO>> Execute(SaveAssetRequest request, IUnitOfWork? uow)
        {   
            ResponseT<AssetDTO> response = new();
            try
            {

                // Se establece fecha de creación y/o actualización del asset
                var assetCreatedAt = DateTime.Now;
                request.CreatedAt = assetCreatedAt;

                //Se determina primero si es alta, entonces se crea el asset padre
                if (request.CommandType.Equals(CommandTypeEnum.Create))
                    await CreateBaseAsset(request, uow);

                //Se obtiene estrategia a utilizar, el tipo de asset que se va a guardar
                var assetStrategy = _assetStrategyFactory.SaveAssetStrategy(request.AssetType);

                //Se realiza el guardado del asset
                await assetStrategy.SaveAsset(request, uow ?? _unitOfWork);

                //Confiramr cambios
                if (uow==null)
                    await _unitOfWork.Commit();

                response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), new AssetDTO { AssetId = request.AssetId, CreatedAt= request.CreatedAt });
            }
            catch (Exception ex)
            {
                if (uow == null)
                    await _unitOfWork.Rollback();
                _logger.LogError($"Error al guardar nuevo registro: {ex.Message}", ex);
                response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
            }

            return response;
        }

        /// <summary>
        /// CreateMainAsset
        /// </summary>
        /// <returns></returns>
        private async Task CreateBaseAsset(SaveAssetRequest request, IUnitOfWork? uow)
        {
            
            // Se obtiene el consecutivo y se genera el AssetId
            int consecutiveNumber = await (uow ?? _unitOfWork)
                .EquipmentRepository.GetNextConsecutiveIdAsync(request.CreatedAt, (int)request.AssetType,
                    EnumExtensions.GetDescription(AssetStatusEnum.Depot));

            request.AssetId = GenerateAssetId(consecutiveNumber);
            

            // Se actualiza el assetid en la tabla
            await (uow ?? _unitOfWork).EquipmentRepository.SaveAssetIdAsync(consecutiveNumber, request.AssetId);
        }

        /// <summary>
        /// GenerateAssetId
        /// </summary>
        /// <param name="consecutiveNumber"></param>
        /// <returns></returns>
        private string GenerateAssetId(int consecutiveNumber)
        {
            // Obtener el año actual en formato de dos dígitos
            string year = DateTime.Now.ToString("yy");

            // Formatear el número consecutivo con 4 dígitos (rellenando con ceros a la izquierda si es necesario)
            string formattedNumber = consecutiveNumber.ToString("D4");

            // Construir el ID de Asset según la regla
            string assetId = $"APD{year}-{formattedNumber}";

            return assetId;

        }
    }
}
