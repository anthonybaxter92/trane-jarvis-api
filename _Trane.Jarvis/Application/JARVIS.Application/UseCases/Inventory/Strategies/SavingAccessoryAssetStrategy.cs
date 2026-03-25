using FluentValidation;
using JARVIS.Application.Helpers;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using System.Text.Json;

namespace JARVIS.Application.UseCases.Inventory.Strategies
{
	/// <summary>
	/// AddingAccessoryAssetStrategy
	/// </summary>
	public class SavingAccessoryAssetStrategy(IValidator<CreateAccessoryRequest> validator) : ISaveAssetBehaviour
    {
        /// <summary>
        /// _validator
        /// </summary>
        private readonly IValidator<CreateAccessoryRequest> _validator = validator;

        /// <summary>
        /// AddAsset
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
                    await unitOfWork.EquipmentRepository.AccessoryInsertAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Update:
                    await unitOfWork.EquipmentRepository.AccessoryUpdateAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.EquipmentRepository.AccessoryDeleteAsync(request.AssetId);
                    break;
            }

        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Accessory> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateAccessoryRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateAccessoryRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            return new Accessory
            {
                AssetId = request.AssetId,
                InvoiceNumber = assetToSave.InvoiceNumber,
                InvoiceDate = assetToSave.InvoiceDate,
                AccessorySerialNumber = assetToSave.AccessorySerialNumber,
                BrandName = assetToSave.BrandName,
                ModelName = assetToSave.ModelName,
                ProviderName = assetToSave.ProviderName,
                ArticleId = assetToSave.ArticleId,
                Cpo = assetToSave.Cpo,
                CpoRitm = assetToSave.CpoRitm,
                RemissionRitm = assetToSave.RemissionRitm,
                RITMReceivedDate = assetToSave.RITMReceivedDate,
                CreatedAt = request.CreatedAt
            };

        }
    }

}
