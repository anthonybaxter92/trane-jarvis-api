using FluentValidation;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using JARVIS.Domain.Entities;
using JARVIS.Shared.Enums;
using JARVIS.Application.Helpers;

namespace JARVIS.Application.UseCases.Inventory.Strategies
{
    /// <summary>
    /// AddingServiceAccountAssetStrategy
    /// </summary>
    /// <param name="validator"></param>
    public class SavingServiceAccountAssetStrategy(IValidator<CreateServiceAccountRequest> validator) : ISaveAssetBehaviour
    {
        private readonly IValidator<CreateServiceAccountRequest> _validator = validator;

        public async Task SaveAsset(SaveAssetRequest request, IUnitOfWork unitOfWork)
        {
            switch (request.CommandType)
            {
                case CommandTypeEnum.Create:

                    await unitOfWork.EquipmentRepository.ServiceAccountInsertAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Update:
                    await unitOfWork.EquipmentRepository.ServiceAccountUpdateAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.EquipmentRepository.ServiceAccountDeleteAsync(request.AssetId);
                    break;
            }
		}

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<ServiceAccount> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateServiceAccountRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateServiceAccountRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            return new ServiceAccount
            {
                AssetId = request.AssetId,
                Title = assetToSave.Title,
                Owner = assetToSave.Owner,
                LastPassword = assetToSave.LastPassword,
                PlantId = assetToSave.PlantId,
                Quantity = assetToSave.Quantity,
                CreatedAt = request.CreatedAt
            };
        }
    }

}
