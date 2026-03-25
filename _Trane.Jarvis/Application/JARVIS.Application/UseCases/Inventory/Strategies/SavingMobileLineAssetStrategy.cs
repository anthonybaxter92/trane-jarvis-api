using FluentValidation;
using JARVIS.Application.Helpers;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Network;
using System.Text.Json;

namespace JARVIS.Application.UseCases.Inventory.Strategies
{
    /// <summary>
    /// AddingMobileLineAssetStrategy
    /// </summary>
    public class SavingMobileLineAssetStrategy(IValidator<CreateMobileLineRequest> validator) : ISaveAssetBehaviour
    {
        /// <summary>
        /// _validator
        /// </summary>
        private readonly IValidator<CreateMobileLineRequest> _validator = validator;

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

                    await unitOfWork.EquipmentRepository.MobileLineInsertAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Update:
                    await unitOfWork.EquipmentRepository.MobileLineUpdateAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.EquipmentRepository.MobileLineDeleteAsync(request.AssetId);
                    break;

            }
        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<MobileLine> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateMobileLineRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateMobileLineRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            return new MobileLine
            {
                LineNumber = assetToSave.LineNumber,
                SIM = assetToSave.SIM,
                StartDate = assetToSave.StartDate,
                EndDate = assetToSave.EndDate,
                CarrierName = assetToSave.CarrierName,
                Plans = assetToSave.Plans,
                MonthlyRent = assetToSave.MonthlyRent,
                Comments = assetToSave.Comments,
                StatusName = assetToSave.StatusName,
                AssetId = request.AssetId,
                CreatedAt = request.CreatedAt
            };
        }
    }

}
