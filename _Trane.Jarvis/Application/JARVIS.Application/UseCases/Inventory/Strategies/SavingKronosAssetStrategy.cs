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
    public class SavingKronosAssetStrategy : ISaveAssetBehaviour
    {
        private readonly IValidator<CreateKronosRequest> _validator;

        /// <summary>
        /// AddingKronosAssetStrategy
        /// </summary>
        /// <param name="validator"></param>
        public SavingKronosAssetStrategy(IValidator<CreateKronosRequest> validator)
        {
            _validator = validator;
        }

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
                    var (assetToCreate, CreateKronosRequest) = await BuildEntityToSave(request);
                    await unitOfWork.NetworkRepository.KronosInsertAsync(assetToCreate);

					//relacion puertos/ nodos

					var assetPort = AssetHelper.BuildAssetPorts(CreateKronosRequest, request.AssetId);
					var assetNode = AssetHelper.BuildAssetNodes(CreateKronosRequest, request.AssetId);

					await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetNode);
					await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetPort);

					break;
                case CommandTypeEnum.Update:
					var (assetToUpdate, UpdateKronosRequest) = await BuildEntityToSave(request);
					await unitOfWork.NetworkRepository.KronosUpdateAsync(assetToUpdate);
                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.NetworkRepository.KronosDeleteAsync(request.AssetId);
                    break;
            }

        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<(Kronos entity, CreateKronosRequest request)> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateKronosRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateKronosRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            var entity = new Kronos
            {
                KronosTitle = assetToSave.Title,
                Ip = assetToSave.Ip,
                PlantId = assetToSave.PlantId,
                AreaId = assetToSave.AreaId,
                PatchPanelName = assetToSave.PatchPanelName,
                NodeName = assetToSave.NodeName,
                SwitchName = assetToSave.SwitchName,
                SwitchSerialNumber = assetToSave.SwitchSerialNumber,
                PortName = assetToSave.PortName,
                IdfName = assetToSave.IdfName,
                AssetId = request.AssetId,
                CreatedAt = request.CreatedAt
            };

            return (entity, assetToSave);
        }
    }

}
