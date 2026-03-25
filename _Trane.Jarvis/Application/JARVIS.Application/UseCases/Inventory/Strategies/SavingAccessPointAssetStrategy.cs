using FluentValidation;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Requests.Network;
using JARVIS.Shared.Requests;
using System.Text.Json;
using JARVIS.Shared.Enums;
using JARVIS.Application.Helpers;
using JARVIS.Shared.DTOs;

namespace JARVIS.Application.UseCases.Inventory.Strategies;

/// <summary>
/// SavingAccessPointAssetStrategy
/// </summary>
/// <param name="validator"></param>
public class SavingAccessPointAssetStrategy(IValidator<CreateAccessPointRequest> validator) : ISaveAssetBehaviour
{
	private readonly IValidator<CreateAccessPointRequest> _validator = validator;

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

                var (assetCreate, createAccessPointRequest) = await BuildEntityToSave(request);

				await unitOfWork.NetworkRepository.AccessPointInsertAsync(assetCreate);

				/*RElacionar puertos o nodos*/

				var assetPort = AssetHelper.BuildAssetPorts(createAccessPointRequest, request.AssetId);

				var assetNode = AssetHelper.BuildAssetNodes(createAccessPointRequest, request.AssetId);

				await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetNode);

				await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetPort);

				break;

            case CommandTypeEnum.Update:
				var (assetUpdate, updateAccessPointRequest) = await BuildEntityToSave(request);
				await unitOfWork.NetworkRepository.AccessPointUpdateAsync(assetUpdate);
                break;

            case CommandTypeEnum.Delete:
                await unitOfWork.NetworkRepository.AccessPointDeleteAsync(request.AssetId);
                break;
        }
	}

    /// <summary>
    /// BuildEntityToSave
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    private async Task<(AccessPoint entity, CreateAccessPointRequest request)> BuildEntityToSave(SaveAssetRequest request)
    {
        //Se deserializa
        var assetToSave = JsonSerializer.Deserialize<CreateAccessPointRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

        //Se valida datos
        await new AssetValidation<CreateAccessPointRequest>().Execute(_validator, assetToSave);

        //Se asignan datos
        var entity = new AccessPoint
        {
            AssetId = request.AssetId,
            AccessPointName = assetToSave.AccessPointName,
            PlantId = assetToSave.PlantId,
            Ip = assetToSave.Ip,
            ModelName = assetToSave.ModelName,
            AccessPointSerialNumber = assetToSave.AccessPointSerialNumber,
            MacAddress = assetToSave.MacAddress,
            PatchPanelName = assetToSave.PatchPanelName,
            NodeName = assetToSave.NodeName,
            SwitchName = assetToSave.SwitchName,
            PortName = assetToSave.PortName,
            IdfName = assetToSave.IdfName,
            CreatedAt = request.CreatedAt

        };

        return (entity, assetToSave);
    }
}