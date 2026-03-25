using FluentValidation;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Requests;
using System.Text.Json;
using JARVIS.Shared.Requests.Equipment;
using JARVIS.Shared.Enums;
using JARVIS.Application.Helpers;
using JARVIS.Shared.DTOs;

namespace JARVIS.Application.UseCases.Inventory.Strategies;

/// <summary>
/// SavingHandHeldsAssetStrategy
/// </summary>
/// <param name="validator"></param>
public class SavingHandHeldsAssetStrategy(IValidator<CreateHandHeldsRequest> validator) : ISaveAssetBehaviour
{
	private readonly IValidator<CreateHandHeldsRequest> _validator = validator;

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

                await unitOfWork.EquipmentRepository.HandHeldsInsertAsync(await BuildEntityToSave(request));
                break;
            case CommandTypeEnum.Update:
                await unitOfWork.EquipmentRepository.HandHeldsUpdateAsync(await BuildEntityToSave(request));
                break;
            case CommandTypeEnum.Delete:
                await unitOfWork.EquipmentRepository.HandHeldsDeleteAsync(request.AssetId);
                break;
        }

	}

    /// <summary>
    /// BuildEntityToSave
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    private async Task<HandHeld> BuildEntityToSave(SaveAssetRequest request)
    {
        //Se deserializa
        var assetToSave = JsonSerializer.Deserialize<CreateHandHeldsRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

        //Se valida datos
        await new AssetValidation<CreateHandHeldsRequest>().Execute(_validator, assetToSave);

        //Se asignan datos
        return new HandHeld
        {
            AssetId = request.AssetId,
            DeviceName = assetToSave.DeviceName,
            StatusName = assetToSave.StatusName,
            ModelName = assetToSave.ModelName,
            HandHeldSerialNumber = assetToSave.HandHeldSerialNumber,
            PlantId = assetToSave.PlantId,
            AreaId = assetToSave.AreaId,
            Soti = assetToSave.Soti,
            CreatedAt = request.CreatedAt
        };
    }
}