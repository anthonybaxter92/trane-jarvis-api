using FluentValidation;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Requests;
using System.Text.Json;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Application.Helpers;

namespace JARVIS.Application.UseCases.Inventory.Strategies
{
    /// <summary>
    /// SavingComputerAssetStrategy
    /// </summary>
    /// <param name="validator"></param>
    public class SavingComputerAssetStrategy(IValidator<ComputerDTO> validator) : ISaveAssetBehaviour
    {
        private readonly IValidator<ComputerDTO> _validator = validator;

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

					var (assetToCreate, ComputerDTO) = await BuildEntityToSave(request);
					await unitOfWork.EquipmentRepository.ComputerInsertAsync(assetToCreate);

					/*RElacionar puertos o nodos*/

					var assetPort = AssetHelper.BuildAssetPorts(ComputerDTO, request.AssetId);
					await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetPort);
					var assetNode = AssetHelper.BuildAssetNodes(ComputerDTO, request.AssetId);
					await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetNode);

					break;
                case CommandTypeEnum.Update:
					var (assetToUpdate, updatePrinterRequest) = await BuildEntityToSave(request);
					await unitOfWork.EquipmentRepository.ComputerUpdateAsync(assetToUpdate);

					/*Relacionar puertos y nodos*/
					var assetUpdatePort = AssetHelper.BuildAssetPorts(updatePrinterRequest, request.AssetId);
					await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetUpdatePort);
					var assetUpdateNode = AssetHelper.BuildAssetNodes(updatePrinterRequest, request.AssetId);
					await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetUpdateNode);

                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.EquipmentRepository.ComputerDeleteAsync(request.AssetId);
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
        private async Task<(Computer entity,ComputerDTO request)> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<ComputerDTO>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<ComputerDTO>().Execute(_validator, assetToSave);

			//Se asignan datos
			var entity = new Computer
            {
                AssetId = request.AssetId,
                SerialNumber = assetToSave.SerialNumber,
                PcTypeName = assetToSave.PcTypeName,
                ModelName = assetToSave.ModelName,
                Ip = assetToSave.Ip,
                OuName = assetToSave.OuName,
                PlantId = assetToSave.PlantId,
                AreaId = assetToSave.AreaId,
                StationName = assetToSave.StationName,
                PatchPanelName = assetToSave.PatchPanelName,
                NodeName = assetToSave.NodeName,
                SwitchName = assetToSave.SwitchName,
                PortName = assetToSave.PortName,
                Comments = assetToSave.Comments,
                EnforcementOT = assetToSave.EnforcementOT,
                Apps = assetToSave.Apps,
                CreatedAt = request.CreatedAt
            };

			return (entity, assetToSave);
		}
	}

}