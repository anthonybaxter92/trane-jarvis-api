using FluentValidation;
using JARVIS.Application.Helpers;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using System.Text.Json;

namespace JARVIS.Application.UseCases.Inventory.Strategies;

/// <summary>
/// AddingOtherDeviceAssetStrategy
/// </summary>
public class SavingOtherDeviceAssetStrategy(IValidator<CreateOtherDeviceRequest> validator) : ISaveAssetBehaviour
{
    /// <summary>
    /// _validator
    /// </summary>
    private readonly IValidator<CreateOtherDeviceRequest> _validator = validator;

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
				var (assetToCreate, CreateOtherDeviceRequest) = await BuildEntityToSave(request);

				await unitOfWork.EquipmentRepository.OtherDeviceInsertAsync(assetToCreate);

				//relacion puertos/ nodos
				var assetPort = AssetHelper.BuildAssetPorts(CreateOtherDeviceRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetPort);
				var assetNode = AssetHelper.BuildAssetNodes(CreateOtherDeviceRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetNode);

				break;
            case CommandTypeEnum.Update:
				var (assetToUpdate, updateOtherDeviceRequest) = await BuildEntityToSave(request);
				await unitOfWork.EquipmentRepository.OtherDeviceUpdateAsync(assetToUpdate);

				//relacion puertos/ nodos
				var assetUpdatePort = AssetHelper.BuildAssetPorts(updateOtherDeviceRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetUpdatePort);
				var assetUpdateNode = AssetHelper.BuildAssetNodes(updateOtherDeviceRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetUpdateNode);
				break;
            case CommandTypeEnum.Delete:
                await unitOfWork.EquipmentRepository.OtherDeviceDeleteAsync(request.AssetId);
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
    private async Task<(OtherDevice entity, CreateOtherDeviceRequest request)> BuildEntityToSave(SaveAssetRequest request)
    {
        //Se deserializa
        var assetToSave = JsonSerializer.Deserialize<CreateOtherDeviceRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

        //Se valida datos
        await new AssetValidation<CreateOtherDeviceRequest>().Execute(_validator, assetToSave);

		//Se asignan datos
		var entity = new OtherDevice
        {
            AssetId = request.AssetId,
            OtherDeviceName = assetToSave.OtherDeviceName,
            SwitchName = assetToSave.SwitchName,
            PatchPanelName = assetToSave.PatchPanelName,
            NodeName = assetToSave.NodeName,
            PortName = assetToSave.PortName,
            PlantId = assetToSave.PlantId,
            IdfName = assetToSave.IdfName,
            VlanName = assetToSave.VlanName,
            CreatedAt = request.CreatedAt
        };

        return (entity, assetToSave);
	}
}
