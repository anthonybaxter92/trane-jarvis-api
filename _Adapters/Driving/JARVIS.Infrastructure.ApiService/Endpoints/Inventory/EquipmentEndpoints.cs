using Microsoft.AspNetCore.Mvc;
using JARVIS.Application.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Equipment;

namespace JARVIS.Infrastructure.ApiService.Endpoints;

/// <summary>
/// SurveysEndpoints
/// </summary>
public static class EquipmentEndpoints
{

	/// <summary>
	/// MapItemsEndpoints
	/// </summary>
	/// <param name="app"></param>
	public static void MapItemsEndpoints(this WebApplication app)
    {

        app.MapGet("/inventory", async ([FromServices] IInventoryGetByType inventoryGetByType, [FromQuery] int category) =>
        {
            if (!Enum.IsDefined(typeof(AssetCategoryEnum), category))
            {
                return Results.BadRequest("Invalid category value.");
            }

            AssetCategoryEnum ecategory = (AssetCategoryEnum)category;
            var result = await inventoryGetByType.Execute(ecategory);
            return Results.Ok(result);
        }).WithName("GetInventory").WithOpenApi().WithTags("Inventory");




        app.MapGet("/equipment", async ([FromServices] IDeviceGetByType deviceGetByType, [FromQuery] int? type) =>
        {
            AssetTypeEnum? etype = type.HasValue ? (AssetTypeEnum?)type.Value : null;

            var result = await deviceGetByType.Execute(etype);
            return Results.Ok(result);

        }).WithName("GetDevices").WithOpenApi().WithTags("Equipment");

        app.MapPost("/equipment/cellphones", async ([FromServices] ISaveAsset addAssetUseCase, CreateCellphoneRequest request) =>
        {
            var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Cellphones, CommandType = CommandTypeEnum.Create });
            return Results.Ok(result);
        }).WithName("CreateCellphone").WithOpenApi().WithTags("Equipment");

        app.MapPost("/equipment/mobile-lines", async ([FromServices] ISaveAsset addAssetUseCase, CreateMobileLineRequest request) =>
        {
            var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.MobileLines , CommandType = CommandTypeEnum.Create });
            return Results.Ok(result);
        }).WithName("CreateMobileLine").WithOpenApi().WithTags("Equipment");

		app.MapPost("/equipment/accessory", async ([FromServices] ISaveAsset addAssetUseCase, CreateAccessoryRequest request) =>
		{
			var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Accessories , CommandType = CommandTypeEnum.Create });
			return Results.Ok(result);
		}).WithName("Createaccessory").WithOpenApi().WithTags("Equipment");

		app.MapPost("/equipment/scanner", async ([FromServices] ISaveAsset addAssetUseCase, CreateScannerRequest request) =>
		{
            var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Scanners , CommandType = CommandTypeEnum.Create });
            return Results.Ok(result);
        }).WithName("CreateScanner").WithOpenApi().WithTags("Equipment");

        app.MapPost("/equipment/handhelds", async ([FromServices] ISaveAsset addAssetUseCase, CreateHandHeldsRequest request) =>
        {
            var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Handhelds , CommandType = CommandTypeEnum.Create });
            return Results.Ok(result);
        }).WithName("Createhandhelds").WithOpenApi().WithTags("Equipment");

		app.MapPost("/equipment/otherdevice", async ([FromServices] ISaveAsset addAssetUseCase, CreateOtherDeviceRequest request) =>
		{
			var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.OtherDevices , CommandType = CommandTypeEnum.Create });
			return Results.Ok(result);
		}).WithName("Createotherdevice").WithOpenApi().WithTags("Equipment");


		app.MapPost("/equipment/service-accounts", async ([FromServices] ISaveAsset addAssetUseCase, CreateServiceAccountRequest request) =>
		{
			var result = await addAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.ServiceAccounts , CommandType = CommandTypeEnum.Create });
			return Results.Ok(result);
		}).WithName("CreateServiceAccounts").WithOpenApi().WithTags("Equipment");




        //PUT
        app.MapPut("/equipment/cellphones/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateCellphoneRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Cellphones, CommandType = CommandTypeEnum.Update, AssetId = id });
            return Results.Ok(result);
        }).WithName("UpdateCellphone").WithOpenApi().WithTags("Equipment");

        app.MapPut("/equipment/mobile-lines/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateMobileLineRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.MobileLines, CommandType = CommandTypeEnum.Update, AssetId = id });
            return Results.Ok(result);
        }).WithName("UpdateMobileLine").WithOpenApi().WithTags("Equipment");

        app.MapPut("/equipment/accessory/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateAccessoryRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Accessories, CommandType = CommandTypeEnum.Update, AssetId = id });
            return Results.Ok(result);
        }).WithName("UpdateAccessory").WithOpenApi().WithTags("Equipment");

        app.MapPut("/equipment/scanner/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateScannerRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Scanners, CommandType = CommandTypeEnum.Update, AssetId = id });
            return Results.Ok(result);
        }).WithName("UpdateScanner").WithOpenApi().WithTags("Equipment");

        app.MapPut("/equipment/handhelds/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateHandHeldsRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.Handhelds, CommandType = CommandTypeEnum.Update, AssetId = id });
            return Results.Ok(result);
        }).WithName("UpdateHandhelds").WithOpenApi().WithTags("Equipment");

        app.MapPut("/equipment/otherdevice/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateOtherDeviceRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.OtherDevices, CommandType = CommandTypeEnum.Update, AssetId = id });
            return Results.Ok(result);
        }).WithName("UpdateOtherDevice").WithOpenApi().WithTags("Equipment");

        app.MapPut("/equipment/service-accounts/{id}", async ([FromServices] ISaveAsset updateAssetUseCase, string id, CreateServiceAccountRequest request) =>
        {
            var result = await updateAssetUseCase.Execute(new SaveAssetRequest { Asset = request, AssetType = AssetTypeEnum.ServiceAccounts, CommandType = CommandTypeEnum.Update, AssetId = id });
            return Results.Ok(result);
        }).WithName("UpdateServiceAccounts").WithOpenApi().WithTags("Equipment");



        //delete
        app.MapDelete("/equipment/cellphones/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.Cellphones, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteCellphone").WithOpenApi().WithTags("Equipment");

        app.MapDelete("/equipment/mobile-lines/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.MobileLines, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteMobileLine").WithOpenApi().WithTags("Equipment");

        app.MapDelete("/equipment/accessory/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.Accessories, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteAccessory").WithOpenApi().WithTags("Equipment");

        app.MapDelete("/equipment/scanner/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.Scanners, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteScanner").WithOpenApi().WithTags("Equipment");

        app.MapDelete("/equipment/handhelds/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.Handhelds, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteHandhelds").WithOpenApi().WithTags("Equipment");

        app.MapDelete("/equipment/otherdevice/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.OtherDevices, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteOtherDevice").WithOpenApi().WithTags("Equipment");

        app.MapDelete("/equipment/service-accounts/{id}", async ([FromServices] ISaveAsset deleteAssetUseCase, string id) =>
        {
            var result = await deleteAssetUseCase.Execute(new SaveAssetRequest { Asset = new(), AssetId = id, AssetType = AssetTypeEnum.ServiceAccounts, CommandType = CommandTypeEnum.Delete });
            return Results.Ok(result);
        }).WithName("DeleteServiceAccounts").WithOpenApi().WithTags("Equipment");


    }

}
