using FluentValidation;
using JARVIS.Application.Helpers;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using System.Text.Json;


namespace JARVIS.Application.UseCases.Inventory.Strategies;

public class SavingOTDeviceAssetStrategy : ISaveAssetBehaviour
{
    private readonly IValidator<CreateOTDeviceRequest> _validator;

	/// <summary>
	/// AddingOTDeviceAssetStrategy
	/// </summary>
	/// <param name="validator"></param>
	public SavingOTDeviceAssetStrategy(IValidator<CreateOTDeviceRequest> validator)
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

   				var (assetToCreate, CreateOTDeviceRequest) = await BuildEntityToSave(request);
				await unitOfWork.NetworkRepository.OTDeviceInsertAsync(assetToCreate);

				//relacion puertos/ nodos

				var assetPort = AssetHelper.BuildAssetPorts(CreateOTDeviceRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetPort);
				var assetNode = AssetHelper.BuildAssetNodes(CreateOTDeviceRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetNode);

				break;
            case CommandTypeEnum.Update:
				var (assetToUpdate, updateOTDeviceRequest) = await BuildEntityToSave(request);
				await unitOfWork.NetworkRepository.OTDeviceUpdateAsync(assetToUpdate);

				//relacion puertos/ nodos

				var assetUpdatePort = AssetHelper.BuildAssetPorts(updateOTDeviceRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetUpdatePort);
				var assetUpdateNode = AssetHelper.BuildAssetNodes(updateOTDeviceRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetUpdateNode);

				break;
            case CommandTypeEnum.Delete:
                await unitOfWork.NetworkRepository.OTDeviceDeleteAsync(request.AssetId);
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
    private async Task<(OTDevice entity, CreateOTDeviceRequest request)> BuildEntityToSave(SaveAssetRequest request)
    {
        //Se deserializa
        var assetToSave = JsonSerializer.Deserialize<CreateOTDeviceRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

        //Se valida datos
        await new AssetValidation<CreateOTDeviceRequest>().Execute(_validator, assetToSave);

        //Se asignan datos
        var entity = new OTDevice
        {
            AssetId = request.AssetId,
            OTDeviceName = assetToSave.OTDeviceName,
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
