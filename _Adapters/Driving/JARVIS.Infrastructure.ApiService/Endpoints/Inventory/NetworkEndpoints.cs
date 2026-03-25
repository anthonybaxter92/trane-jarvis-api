using JARVIS.Application.Ports;
using JARVIS.Application.UseCases;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Network;
using Microsoft.AspNetCore.Mvc;

namespace JARVIS.Infrastructure.ApiService.Endpoints;

/// <summary>
/// NetworkEndpoints
/// </summary>
public static class NetworkEndpoints
{
	/// <summary>
	/// MapNetworksEndpoints
	/// </summary>
	/// <param name="app"></param>
	public static void MapNetworksEndpoints(this WebApplication app)
	{

        app.MapGet("/network", async ([FromServices] INetworkGetByType useCase, [FromQuery] int? itemType) =>
        {
            AssetTypeEnum? networkType = itemType.HasValue ? (AssetTypeEnum?)itemType.Value : null;
            var result = await useCase.Execute(networkType);
            return Results.Ok(result);

        }).WithName("GetSwitch").WithOpenApi().WithTags("Network");

		app.MapPost("/network/padlock", async ([FromServices] ISaveAsset addAssetUseCase, CreatePadLockRequest request) =>
		{
			var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.PadLock });
			return Results.Ok(result);
		}).WithName("CreatePadLock").WithOpenApi().WithTags("Network");

		app.MapPost("/network/printer", async ([FromServices] ISaveAsset addAssetUseCase, CreatePrinterRequest request) =>
		{
			var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Printers });
			return Results.Ok(result);
		}).WithName("CreatePrinter").WithOpenApi().WithTags("Network");

		app.MapPost("/network/ups", async ([FromServices] ISaveAsset addAssetUseCase, CreateUpsRequest request) =>
		{
			var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.UPS });
			return Results.Ok(result);
		}).WithName("CreateUps").WithOpenApi().WithTags("Network");

		app.MapPost("/network/vlans", async ([FromServices] ISaveAsset addAssetUseCase, CreateVlanRequest request) =>
        {
            var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.VLANS });
            return Results.Ok(result);
        }).WithName("CreateVlans").WithOpenApi().WithTags("Network");

		app.MapPost("/network/accesspoint", async ([FromServices] ISaveAsset addAssetUseCase, CreateAccessPointRequest request) =>
		{
			var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.AccessPoints });
			return Results.Ok(result);
		}).WithName("CreateAccessPoint").WithOpenApi().WithTags("Network");

        app.MapPost("/network/kronos", async ([FromServices] ISaveAsset addAssetUseCase, CreateKronosRequest request) =>
        {
            var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Kronos });
            return Results.Ok(result);
        }).WithName("CreateKronos").WithOpenApi().WithTags("Network");

		app.MapPost("/network/otdevices", async ([FromServices] ISaveAsset addAssetUseCase, CreateOTDeviceRequest request) =>
		{
			var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.OTDevices });
			return Results.Ok(result);
		}).WithName("CreateOtDevices").WithOpenApi().WithTags("Network");

		app.MapPost("/network/cctv", async ([FromServices] ISaveAsset addAssetUseCase, CreateCctvRequest request) =>
        {
            var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.CCTV });
            return Results.Ok(result);
        }).WithName("CreateCctv").WithOpenApi().WithTags("Network");




        //put

        app.MapPut("/network/padlock/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreatePadLockRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest
            {
                Asset = request,
                AssetType = AssetTypeEnum.PadLock,
                CommandType = CommandTypeEnum.Update,
                AssetId = id
            });
            return Results.Ok(result);
        }).WithName("UpdatePadLock").WithOpenApi().WithTags("Network");

        app.MapPut("/network/printer/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreatePrinterRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest
            {
                Asset = request,
                AssetType = AssetTypeEnum.Printers,
                CommandType = CommandTypeEnum.Update,
                AssetId = id
            });
            return Results.Ok(result);
        }).WithName("UpdatePrinter").WithOpenApi().WithTags("Network");

        app.MapPut("/network/ups/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateUpsRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest
            {
                Asset = request,
                AssetType = AssetTypeEnum.UPS,
                CommandType = CommandTypeEnum.Update,
                AssetId = id
            });
            return Results.Ok(result);
        }).WithName("UpdateUps").WithOpenApi().WithTags("Network");

        app.MapPut("/network/vlans/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateVlanRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest
            {
                Asset = request,
                AssetType = AssetTypeEnum.VLANS,
                CommandType = CommandTypeEnum.Update,
                AssetId = id
            });
            return Results.Ok(result);
        }).WithName("UpdateVlans").WithOpenApi().WithTags("Network");

        app.MapPut("/network/accesspoint/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateAccessPointRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest
            {
                Asset = request,
                AssetType = AssetTypeEnum.AccessPoints,
                CommandType = CommandTypeEnum.Update,
                AssetId = id
            });
            return Results.Ok(result);
        }).WithName("UpdateAccessPoint").WithOpenApi().WithTags("Network");

        app.MapPut("/network/kronos/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateKronosRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest
            {
                Asset = request,
                AssetType = AssetTypeEnum.Kronos,
                CommandType = CommandTypeEnum.Update,
                AssetId = id
            });
            return Results.Ok(result);
        }).WithName("UpdateKronos").WithOpenApi().WithTags("Network");

        app.MapPut("/network/otdevices/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateOTDeviceRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest
            {
                Asset = request,
                AssetType = AssetTypeEnum.OTDevices,
                CommandType = CommandTypeEnum.Update,
                AssetId = id
            });
            return Results.Ok(result);
        }).WithName("UpdateOtDevices").WithOpenApi().WithTags("Network");

        app.MapPut("/network/cctv/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateCctvRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest
            {
                Asset = request,
                AssetType = AssetTypeEnum.CCTV,
                CommandType = CommandTypeEnum.Update,
                AssetId = id
            });
            return Results.Ok(result);
        }).WithName("UpdateCctv").WithOpenApi().WithTags("Network");



        //delete

        app.MapDelete("/network/padlock/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.PadLock, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeletePadLock").WithOpenApi().WithTags("Network");

        app.MapDelete("/network/printer/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.Printers, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeletePrinter").WithOpenApi().WithTags("Network");

        app.MapDelete("/network/ups/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.UPS, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteUps").WithOpenApi().WithTags("Network");

        app.MapDelete("/network/vlans/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.VLANS, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteVlans").WithOpenApi().WithTags("Network");

        app.MapDelete("/network/accesspoint/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.AccessPoints, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteAccessPoint").WithOpenApi().WithTags("Network");

        app.MapDelete("/network/kronos/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.Kronos, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteKronos").WithOpenApi().WithTags("Network");

        app.MapDelete("/network/otdevices/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.OTDevices, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteOtDevices").WithOpenApi().WithTags("Network");

        app.MapDelete("/network/cctv/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.CCTV, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteCctv").WithOpenApi().WithTags("Network");



    }
}
