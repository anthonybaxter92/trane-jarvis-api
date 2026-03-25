using FluentValidation;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Requests.Network;
using JARVIS.Shared.Requests;
using System.Text.Json;
using JARVIS.Shared.Enums;
using JARVIS.Application.Helpers;

namespace JARVIS.Application.UseCases.Inventory.Strategies
{
    /// <summary>
    /// AddingUpsAssetStrategy
    /// </summary>
    public class SavingUpsAssetStrategy(IValidator<CreateUpsRequest> validator) : ISaveAssetBehaviour
    {
        private readonly IValidator<CreateUpsRequest> _validator = validator;

        /// <summary>
        /// SaveAsset
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        public async Task SaveAsset(SaveAssetRequest request, IUnitOfWork unitOfWork)
        {   
            switch (request.CommandType)
            {
                case CommandTypeEnum.Create:
                    var (assetCreate, createUpsRequest) = await BuildEntityToSave(request);
                    await unitOfWork.NetworkRepository.UpsInsertAsync(assetCreate);
					
                    // relacion solo con puertos
					var assetPort = AssetHelper.BuildAssetPorts(createUpsRequest, request.AssetId);
					await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetPort);

					break;
                case CommandTypeEnum.Update:
					var (assetUpdate, updateUpsRequest) = await BuildEntityToSave(request);
					await unitOfWork.NetworkRepository.UpsUpdateAsync(assetUpdate);
					// relacion solo con puertos
					var assetupdatePort = AssetHelper.BuildAssetPorts(updateUpsRequest, request.AssetId);
					await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetupdatePort);
					break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.NetworkRepository.UpsDeleteAsync(request.AssetId);
					await unitOfWork.NetworkRepository.AssetPortDeleteAsync(request.AssetId);
					break;
            }
        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<(Ups entity, CreateUpsRequest request)> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateUpsRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateUpsRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            var entity = new Ups
            {
                UpsTitle = assetToSave.UpsTitle,
                ModelName = assetToSave.ModelName,
                UpsSerialNumber = assetToSave.UpsSerialNumber,
                IdfName = assetToSave.IdfName,
                Ip = assetToSave.Ip,
                SwitchName = assetToSave.SwitchName,
                PortName = assetToSave.PortName,
                Coments = assetToSave.Coments,
                AssetId = request.AssetId,
                CreatedAt = request.CreatedAt
            };

            return (entity, assetToSave);
        }
    }

}
