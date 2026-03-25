using JARVIS.Application.Ports;
using JARVIS.Application.UseCases.Order.Behaviours;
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
    public class ReceivingOrderAccessoryStrategy(ISaveAsset addAssetUseCase) : IOrderCommandBehaviour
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
            var assetsToSave = JsonSerializer.Deserialize<ReceiveOrderAccessoryRequest>(JsonSerializer.Serialize(request.OrderData))!;

            // 🔄 Guardar cada accesorio en la orden
            foreach (var accessory in assetsToSave.Accessories)
            {


               



                var result = await _addAssetUseCase.Execute(new SaveAssetRequest { Asset = accessory, AssetType = AssetTypeEnum.Accessories });

                // Lanza una excepción con el mensaje del result
                if (result.Code != 200)
                    throw new Exception(result.Message);
            }


            //validar parcial
            var status = "parcial";

            // Actualizar la orden de accesorio
            await unitOfWork.OrderRepository.ReceiveOrderAsync(request.OrderId, false);

            return $"Accesorios agregados.";
        }
    }
}
