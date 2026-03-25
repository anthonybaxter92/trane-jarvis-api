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
    /// SavingCctvAssetStrategy
    /// </summary>
    /// <param name="validator"></param>
    public class SavingCctvAssetStrategy(IValidator<CreateCctvRequest> validator) : ISaveAssetBehaviour
    {
        private readonly IValidator<CreateCctvRequest> _validator = validator;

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
					var (assetToCreate, CreateCctvRequest) = await BuildEntityToSave(request);

					await unitOfWork.NetworkRepository.CctvInsertAsync(assetToCreate);

					//relacion puertos/ nodos
					var assetPort = AssetHelper.BuildAssetPorts(CreateCctvRequest, request.AssetId);
					await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetPort);
					var assetNode = AssetHelper.BuildAssetNodes(CreateCctvRequest, request.AssetId);
					await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetNode);

                    break;
                case CommandTypeEnum.Update:
					var (assetToUpdate, UpdateCctvRequest) = await BuildEntityToSave(request);
					await unitOfWork.NetworkRepository.CctvUpdateAsync(assetToUpdate);

					//relacion puertos/ nodos
					var assetUpdatePort = AssetHelper.BuildAssetPorts(UpdateCctvRequest, request.AssetId);
					await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetUpdatePort);
					var assetUpdateNode = AssetHelper.BuildAssetNodes(UpdateCctvRequest, request.AssetId);
					await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetUpdateNode);

					break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.NetworkRepository.CctvDeleteAsync(request.AssetId);
					await unitOfWork.NetworkRepository.AssetNodeDeleteAsync(request.AssetId);
					await unitOfWork.NetworkRepository.AssetPortDeleteAsync(request.AssetId);
					break;
            }

        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<(Cctv entity, CreateCctvRequest request)> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateCctvRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateCctvRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            var entity = new Cctv
            {
                CctvName = assetToSave.CctvName,
                //CctvId = assetToSave.CctvId,
                PatchPanelName = assetToSave.PatchPanelName,
                PortName = assetToSave.PortName,
                NodeName = assetToSave.NodeName,
                SwitchName = assetToSave.SwitchName,
                IdfName = assetToSave.IdfName,
                AssetId = request.AssetId,
                CreatedAt = request.CreatedAt
            };

            return (entity, assetToSave);
        }
    }
}
