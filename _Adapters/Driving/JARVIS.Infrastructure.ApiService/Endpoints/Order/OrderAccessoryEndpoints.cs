using JARVIS.Application.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using Microsoft.AspNetCore.Mvc;

namespace JARVIS.Infrastructure.ApiService.Endpoints;


//public static class OrderAccessoryEndpoints
//{
//    //public static void MapOrderAccessoryEndpoints(this WebApplication app)
//    //{
//    //    app.MapPost("/orders/accessories/receive", async ([FromServices] IOrderAccessory orderAccessoryUseCase, ReceiveOrderAccessoryRequest request) =>
//    //    {
//    //        var result = await orderAccessoryUseCase.Receive(request);
//    //        return Results.Ok(result);
//    //    }).WithName("ReceiveOrderAccesssory").WithOpenApi().WithTags("Orders");
//    //}

//}

/// <summary>
/// OrderAccessoryEndpoints
/// </summary>
public static class OrderAccessoryEndpoints
{
	/// <summary>
	/// MapOrderAccessoryEndpoints
	/// </summary>
	/// <param name="app"></param>
	public static void MapOrderAccessoryEndpoints(this WebApplication app)
    {

        //app.MapGet("/orders/accessories", async ([FromServices] IOrderAccessory orderAccessoryUseCase) =>
        //{
        //    var result = await orderAccessoryUseCase.GetAll();
        //    return Results.Ok(result);
        //}).WithName("GetOrderAccessories").WithOpenApi().WithTags("Orders");

        //app.MapGet("/orders/accessories/{id}", async ([FromServices] IOrderAccessory orderAccessoryUseCase, int id) =>
        //{
        //	var result = await orderAccessoryUseCase.GetById(id);
        //	return Results.Ok(result);
        //}).WithName("GetOrderAccessoriesById").WithOpenApi().WithTags("Orders");

        //app.MapPost("/orders/accessories", async ([FromServices] IOrderAccessory orderAccessoryUseCase, OrderAccessoryCreateRequest request) =>
        //      {

        //          var result = await orderAccessoryUseCase.Create(request);
        //          return Results.Ok(result);
        //      }).WithName("CreateOrderAccessory").WithOpenApi().WithTags("Orders");

        //      app.MapPut("/orders/accessories/{id}", async ([FromServices] IOrderAccessory orderAccessoryUseCase, int id, OrderAccessoryUpdateRequest request) =>
        //      {
        //          var result = await orderAccessoryUseCase.Update(id, request);
        //          return Results.Ok(result);
        //      }).WithName("UpdateOrderAccessory").WithOpenApi().WithTags("Orders");

        //      app.MapDelete("/orders/accessories/{id}", async ([FromServices] IOrderAccessory orderAccessoryUseCase, int id) =>
        //      {
        //          var result = await orderAccessoryUseCase.Delete(id);
        //          return Results.Ok(result);
        //      }).WithName("DeleteOrderAccessory").WithOpenApi().WithTags("Orders");

        //      app.MapPost("/orders/accessories/receive", async ([FromServices] IOrderAccessory orderAccessoryUseCase, ReceiveOrderAccessoryRequest request) =>
        //      {
        //          var result = await orderAccessoryUseCase.Receive(request);
        //          return Results.Ok(result);
        //      }).WithName("ReceiveOrderAccessory").WithOpenApi().WithTags("Orders");




        app.MapGet("/orders/accessories/{id}", async ([FromServices] IOrderQuery orderQuery, int id) =>
        {
            var result = await orderQuery.OrderAccessoryGetById(id);
            return Results.Ok(result);
        }).WithName("GetAccessoryOrderById").WithOpenApi().WithTags("Orders");




        app.MapGet("/orders/accessories", async ([FromServices] IOrderQuery orderQuery) =>
        {
            var result = await orderQuery.OrderAccessoryGetAll();
            return Results.Ok(result);
        }).WithName("GetAccessoryOrders").WithOpenApi().WithTags("Orders");



        app.MapPost("/orders/accessories", async ([FromServices] IOrderCommand orderCommand, SaveOrderAccessoryRequest request) =>
        {
            var result = await orderCommand.Execute(new OrderCommandRequest { UserSession = request.UserSession, OrderData = request, CommandType = CommandTypeEnum.Create, OrderType = OrderTypeEnum.Accessory });
            return Results.Ok(result);
        }).WithName("CreateOrderAccessory").WithOpenApi().WithTags("Orders");


        app.MapPut("/orders/accessories/{id}", async (IOrderCommand orderCommand, int id, SaveOrderAccessoryRequest request) =>
        {
            var result = await orderCommand.Execute(new OrderCommandRequest { UserSession = request.UserSession, OrderData = request, CommandType = CommandTypeEnum.Update, OrderType = OrderTypeEnum.Accessory, OrderId = id });
            return Results.Ok(result);


        }).WithName("UpdateOrderAccessory").WithOpenApi().WithTags("Orders");


        app.MapDelete("/orders/accessories/{id}", async (IOrderCommand orderCommand, int id) =>
        {
            var result = await orderCommand.Execute(new OrderCommandRequest { CommandType = CommandTypeEnum.Delete, OrderType = OrderTypeEnum.Accessory, OrderId = id });
            return Results.Ok(result);
        }).WithName("DeleteOrderAccessory").WithOpenApi().WithTags("Orders");




        app.MapPost("/orders/accessories/receive/{id}", async ([FromServices] IOrderCommand orderCommand, int id, ReceiveOrderAccessoryRequest request) =>
        {
            var result = await orderCommand.Execute(new OrderCommandRequest { UserSession = request.UserSession, OrderData = request, CommandType = CommandTypeEnum.Receive, OrderType = OrderTypeEnum.Accessory, OrderId = id });
            return Results.Ok(result);

        }).WithName("ReceiveAccessory").WithOpenApi().WithTags("Orders");



    }
}
