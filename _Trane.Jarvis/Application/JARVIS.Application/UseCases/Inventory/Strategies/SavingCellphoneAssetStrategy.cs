using FluentValidation;
using JARVIS.Application.Helpers;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Strategies
{
    /// <summary>
    /// SavingCellphoneAssetStrategy
    /// </summary>
    public class SavingCellphoneAssetStrategy : ISaveAssetBehaviour
    {
        private readonly IValidator<CreateCellphoneRequest> _validator;

        /// <summary>
        /// AddingCellphoneAssetStrategy
        /// </summary>
        /// <param name="validator"></param>
        public SavingCellphoneAssetStrategy(IValidator<CreateCellphoneRequest> validator)
        {
            _validator = validator;
        }
        
        /// <summary>
        /// ExecuteAsync
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task SaveAsset(SaveAssetRequest request, IUnitOfWork unitOfWork)
        {
            switch (request.CommandType)
            {
                case CommandTypeEnum.Create:
                    await unitOfWork.EquipmentRepository.CellphoneInsertAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Update:
                    await unitOfWork.EquipmentRepository.CellphoneUpdateAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.EquipmentRepository.CellphoneDeleteAsync(request.AssetId);
                    break;
            }
        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Cellphone> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateCellphoneRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateCellphoneRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            return new Cellphone
            {
                BrandName = assetToSave.BrandName,
                Capacity = assetToSave.Capacity,
                Comments = assetToSave.Comments,
                WarrantyEndDate = assetToSave.WarrantyEndDate,
                Imei = assetToSave.Imei,
                ModelName = assetToSave.ModelName,
                SerialNumber = assetToSave.SerialNumber,
                AssetId = request.AssetId,
                CreatedAt = request.CreatedAt
            };
        }
    }
}
