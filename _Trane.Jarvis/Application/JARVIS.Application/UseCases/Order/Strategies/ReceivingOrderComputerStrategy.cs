using FluentValidation;
using JARVIS.Application.Ports;
using JARVIS.Application.UseCases.Order.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Order.Strategies
{
    public class ReceivingOrderComputerStrategy(ISaveAsset addAssetUseCase) : IOrderCommandBehaviour
    {
        

        private readonly ISaveAsset _addAssetUseCase = addAssetUseCase;

        /// <summary>
        /// Execute
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task<string> Execute(OrderCommandRequest request, IUnitOfWork unitOfWork)
        {
            var assetsToSave = JsonSerializer.Deserialize<ReceiveOrderComputerRequest>(JsonSerializer.Serialize(request.OrderData))!;

            // 🔄 Guardar cada computadora en la orden
            foreach (var computer in assetsToSave.Computers)
            {
                var result = await _addAssetUseCase.Execute(new SaveAssetRequest { Asset = computer, AssetType = AssetTypeEnum.Computers });

                // Lanza una excepción con el mensaje del result
                if (result.Code!=200)
                    throw new Exception(result.Message);
            }


            // Actualizar la orden de computadora
            await unitOfWork.OrderRepository.ReceiveOrderAsync(request.OrderId, false);

            return $"Computadoras agregadas.";
        }
    }
}
