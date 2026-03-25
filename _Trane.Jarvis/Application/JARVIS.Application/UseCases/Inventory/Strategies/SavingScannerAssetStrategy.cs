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
    /// AddingScannerAssetStrategy
    /// </summary>
    public class SavingScannerAssetStrategy(IValidator<CreateScannerRequest> validator) : ISaveAssetBehaviour
    {
        /// <summary>
        /// _validator
        /// </summary>
        private readonly IValidator<CreateScannerRequest> _validator = validator;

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

                    await unitOfWork.NetworkRepository.ScannerInsertAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Update:
                    await unitOfWork.NetworkRepository.ScannerUpdateAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.NetworkRepository.ScannerDeleteAsync(request.AssetId);
                    break;
            }
        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Scanner> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateScannerRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateScannerRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            return new Scanner
            {
                PlantId = assetToSave.PlantId,
                AreaId = assetToSave.AreaId,
                OnVti = assetToSave.OnVti,
                StationName = assetToSave.StationName,
                BrandName = assetToSave.BrandName,
                ModelName = assetToSave.ModelName,
                ScannerSerialNumber = assetToSave.ScannerSerialNumber,
                OnComputer = assetToSave.OnComputer,
                ServiceTag = assetToSave.ServiceTag,
                Config = assetToSave.Config,
                AssetId = request.AssetId,
                CreatedAt = request.CreatedAt
            };
        }
    }

}
