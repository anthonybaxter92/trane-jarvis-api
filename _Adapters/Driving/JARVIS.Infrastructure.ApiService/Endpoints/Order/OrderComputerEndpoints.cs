using JARVIS.Application.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using Microsoft.AspNetCore.Mvc;

namespace JARVIS.Infrastructure.ApiService.Endpoints
{
	/// <summary>
	/// OrderComputerEndpoints
	/// </summary>
	public static class OrderComputerEndpoints
	{
		/// <summary>
		/// MapOrderEndpoints
		/// </summary>
		/// <param name="app"></param>
		public static void MapOrderEndpoints(this WebApplication app)
		{

			app.MapGet("/orders/computers/{id}", async ([FromServices] IOrderQuery orderComputer, int id) =>
			{
				var result = await orderComputer.OrderComputerGetById(id);
				return Results.Ok(result);
			}).WithName("GetComputerOrderById").WithOpenApi().WithTags("Orders");




			app.MapGet("/orders/computers", async ([FromServices] IOrderQuery orderComputer) =>
			{
				var result = await orderComputer.OrderComputerGetAll();
				return Results.Ok(result);
			}).WithName("GetComputerOrders").WithOpenApi().WithTags("Orders");



			app.MapPost("/orders/computers", async ([FromServices] IOrderCommand orderCommand, SaveOrderComputerRequest request) =>
			{
				var result = await orderCommand.Execute(new OrderCommandRequest { UserSession = request.UserSession, OrderData = request, CommandType = CommandTypeEnum.Create, OrderType = OrderTypeEnum.Computer });
				return Results.Ok(result);
			}).WithName("CreateOrderComputer").WithOpenApi().WithTags("Orders");


			app.MapPut("/orders/computers/{id}", async (IOrderCommand orderCommand, int id, SaveOrderComputerRequest request) =>
			{
				var result = await orderCommand.Execute(new OrderCommandRequest { UserSession = request.UserSession, OrderData = request, CommandType = CommandTypeEnum.Update, OrderType = OrderTypeEnum.Computer, OrderId = id });
				return Results.Ok(result);


			}).WithName("UpdateOrderComputer").WithOpenApi().WithTags("Orders");


			app.MapDelete("/orders/computers/{id}", async (IOrderCommand orderCommand, int id) =>
			{
				var result = await orderCommand.Execute(new OrderCommandRequest { CommandType = CommandTypeEnum.Delete, OrderType = OrderTypeEnum.Computer, OrderId = id });
				return Results.Ok(result);
			}).WithName("DeleteOrderComputer").WithOpenApi().WithTags("Orders");




			app.MapPost("/orders/computers/receive/{id}", async ([FromServices] IOrderCommand orderCommand, int id, ReceiveOrderComputerRequest request) =>
			{
				var result = await orderCommand.Execute(new OrderCommandRequest { UserSession = request.UserSession, OrderData = request, CommandType = CommandTypeEnum.Receive, OrderType = OrderTypeEnum.Computer, OrderId = id });
				return Results.Ok(result);

			}).WithName("ReceiveComputer").WithOpenApi().WithTags("Orders");


		}
	}

	public class RitmRequest
	{
		public string Title { get; set; } = string.Empty;
	}
	public class CreateComputerRequest
	{
		public string ComputerSerialNumber { get; set; } = string.Empty;
		public string PcTypeName { get; set; } = string.Empty;
		public int ModelName { get; set; }
		public string Status { get; set; } = string.Empty;
		public string IpAddress { get; set; } = string.Empty;
		public int OuId { get; set; }
		public int PlantId { get; set; }
		public int AreaId { get; set; }
		public string StationName { get; set; } = string.Empty;
		public string PatchPanelName { get; set; } = string.Empty;
		public string NodeName { get; set; } = string.Empty;
		public string SwitchName { get; set; } = string.Empty;
		public string SwitchSerialNumber { get; set; } = string.Empty;
		public string SwitchPortName { get; set; } = string.Empty;
		public int VlanId { get; set; }
		public int VlanArea { get; set; }
		public string Comments { get; set; } = string.Empty;
		public bool EnforcementOT { get; set; }
		public string Apps { get; set; } = string.Empty;
		public List<RitmRequest> Ritm { get; set; } = new();

		public string AssetTag { get; set; }  // Anexo
		public string? ReplacedAssetTag { get; set; } // Reemplazo Anexo
	}

}
