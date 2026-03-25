using FluentValidation;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Requests.Network;
using JARVIS.Shared.Requests;
using System.Text.Json;
using JARVIS.Shared.Enums;
using JARVIS.Application.Helpers;


namespace JARVIS.Application.UseCases.Inventory.Strategies;

public class SavingPrinterAssetStrategy : ISaveAssetBehaviour
{
    private readonly IValidator<CreatePrinterRequest> _validator;

    /// <summary>
    /// AddingPrinterAssetStrategy
    /// </summary>
    /// <param name="validator"></param>
    public SavingPrinterAssetStrategy(IValidator<CreatePrinterRequest> validator)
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

                var (assetToCreate, createPrinterRequest) = await BuildEntityToSave(request);

                await unitOfWork.NetworkRepository.PrinterInsertAsync(assetToCreate);
                
                /*Relacionar puertos o nodos*/
                
                var assetPort = AssetHelper.BuildAssetPorts(createPrinterRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetPort);

				var assetNode = AssetHelper.BuildAssetNodes(createPrinterRequest, request.AssetId);
                await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetNode);

                break;
            case CommandTypeEnum.Update:
                var (assetToUpdate, updatePrinterRequest) = await BuildEntityToSave(request);
                await unitOfWork.NetworkRepository.PrinterUpdateAsync(assetToUpdate);
				/*Relacionar puertos o nodos*/

				var assetUpdatePort = AssetHelper.BuildAssetPorts(updatePrinterRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetPortDeleteAndInsertAsync(assetUpdatePort);

				var assetUpdateNodes = AssetHelper.BuildAssetNodes(updatePrinterRequest, request.AssetId);
				await unitOfWork.NetworkRepository.AssetNodeDeleteAndInsertAsync(assetUpdateNodes);

				break;
            case CommandTypeEnum.Delete:
                await unitOfWork.NetworkRepository.PrinterDeleteAsync(request.AssetId);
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

    private async Task<(Printer entity, CreatePrinterRequest request)> BuildEntityToSave(SaveAssetRequest request)
    {
        // Se deserializa
        var assetToSave = JsonSerializer.Deserialize<CreatePrinterRequest>(
            JsonSerializer.Serialize(request.Asset)) ?? new();

        // Se valida datos
        await new AssetValidation<CreatePrinterRequest>().Execute(_validator, assetToSave);

        // Se asignan datos
        var entity = new Printer
        {
            PlantId = assetToSave.PlantId,
            AreaId = assetToSave.AreaId,
            StationName = assetToSave.StationName,
            BrandName = assetToSave.BrandName,
            ModelName = assetToSave.ModelName,
            SerialNumber = assetToSave.SerialNumber,
            NodeName = assetToSave.NodeName,
            IpAddress = assetToSave.IpAddress,
            SwitchName = assetToSave.SwitchName,
            PortName = assetToSave.PortName,
            IdfName = assetToSave.IdfName,
            Dpi = assetToSave.Dpi,
            Cutter = assetToSave.Cutter,
            CUPS = assetToSave.CUPS,
            PrinterName = assetToSave.PrinterName,
            ConComputerST = assetToSave.ConComputerST,
            Config = assetToSave.Config,
            Verify = assetToSave.Verify,
            DateVerify = assetToSave.DateVerify,
            Interface = assetToSave.Interface,
            MaintenancePolicy = assetToSave.MaintenancePolicy,
            AssetId = request.AssetId,
            CreatedAt = request.CreatedAt
        };

        return (entity, assetToSave);
    }
}