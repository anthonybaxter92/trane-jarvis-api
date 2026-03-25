using Azure.Core;
using Dapper;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports.Repositories;
using JARVIS.Infrastructure.MSSQL;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Repositories
{
    public partial class OrderRepository : IOrderRepository
    {
        private readonly DataContext _dataContext;


        public OrderRepository(DataContext context) { _dataContext = context; }

        #region procedures

        private const string proc_OrdersInsert = "proc_OrdersInsert";
        private const string proc_OrderComputerInsert = "proc_OrderComputerInsert";
        private const string proc_RitmInsert = "proc_RitmInsert";
        private const string proc_GetAllComputersOrders = "proc_GetAllComputersOrders";
        private const string proc_OrderComputerUpdate = "proc_OrderComputerUpdate";


        #endregion




        #region Orders

        public async Task<int> GenerateNewOrderAsync(Order entity)
        {
            var newOrder = new 
            {
                OrderType = entity.OrderType,
                OrderStatus = entity.OrderStatus,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt
            };


            var orderId = await _dataContext.QuerySingleAsync<int>(proc_OrdersInsert, newOrder);
            return orderId;
        }

        public async Task CancelOrderAsync(int orderId)
        {
            var orderToCancel = new
            {
                OrderId = orderId,
                OrderStatus = OrderStatusEnum.Canceled.GetDescription() // ⬅️ Obtiene "Cancelado"
            };

            await _dataContext.ExecuteAsync(
                "UPDATE Orders SET OrderStatus = @OrderStatus WHERE OrderId = @OrderId",
                orderToCancel,
                commandType: CommandType.Text
            );
        }

        public async Task ReceiveOrderAsync(int orderId, bool isPartial)
        {
            var newStatus = isPartial
                ? OrderStatusEnum.PartialPending.GetDescription()  // ⬅️ Obtiene "Pendiente Parcial"
                : OrderStatusEnum.Received.GetDescription();        // ⬅️ Obtiene "Recibido"

            var orderToUpdate = new { OrderId = orderId, OrderStatus = newStatus };

            await _dataContext.ExecuteAsync(
                "UPDATE Orders SET OrderStatus = @OrderStatus WHERE OrderId = @OrderId",
                orderToUpdate,
                commandType: CommandType.Text
            );
        }

        #endregion


        #region OrderComputers
        public async Task<int> AddOrderComputerAsync(OrderComputer order, List<RitmDto> ritmList)
        {
            var orderId = await _dataContext.QuerySingleAsync<int>(proc_OrderComputerInsert, order);

            foreach (var ritm in ritmList)
            {
                await _dataContext.ExecuteAsync(proc_RitmInsert, new
                {
                    OrderId = order.OrderId,
                    ritm.RitmName,
                    ritm.StatusRitm
                });
            }
            return orderId;
        }

        public async Task UpdateOrderComputerAsync(OrderComputer order, List<RitmDto> ritmList)
        {
            var parameters = new
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                Request = order.Request,
                Quantity = order.Quantity,
                PcTypeName = order.PcTypeName,
                UnitCost = order.UnitCost,
                TotalCost = order.TotalCost,
                ReplacedAssetTag = order.ReplacedAssetTag,
                Eta = order.Eta,
                Comments = order.Comments,
                Po = order.Po
            };

            // Ejecutar el procedimiento almacenado para actualizar la orden
            await _dataContext.ExecuteAsync(proc_OrderComputerUpdate, parameters);

            // Eliminar los RITM actuales relacionados con la orden
            await _dataContext.ExecuteAsync("DELETE FROM Ritm WHERE OrderId = @OrderId", new { OrderId = order.OrderId }, commandType: CommandType.Text);

            // Insertar los nuevos RITM
            foreach (var ritm in ritmList)
            {
                await _dataContext.ExecuteAsync(proc_RitmInsert, new
                {
                    OrderId = order.OrderId,
                    ritm.RitmName,
                    ritm.StatusRitm
                });
            }

        }


        public async Task<List<OrderComputerDTO>> OrderComputerGetAllAsync()
        {

            // Obtener todas las órdenes de la base de datos
            var orders = await _dataContext.QueryAsync<OrderComputerDTO>("proc_OrderComputerGetAll");

            // Obtener todos los RITM de la base de datos
            var ritms = await _dataContext.QueryAsync<RitmDto>("SELECT OrderId, RitmId, RitmName, StatusRitm FROM Ritm", commandType: CommandType.Text);

            // Agrupar RITM por OrderId
            var ritmGrouped = ritms.GroupBy(r => r.OrderId)
                                   .ToDictionary(g => g.Key, g => g.ToList());

            // Mapear las órdenes a ComputerOrderResponse y agregar los RITM correspondientes
            List<OrderComputerDTO> list = orders.Select(order => new OrderComputerDTO
            {
                Status =order.Status,
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                Request = order.Request,
                Quantity = order.Quantity,
                PcTypeName = order.PcTypeName,
                UnitCost = order.UnitCost,
                TotalCost = order.TotalCost,
                ReplacedAssetTag = order.ReplacedAssetTag,
                Eta = order.Eta,
                Comments = order.Comments,
                Po = order.Po,
                Ritm = ritmGrouped.ContainsKey(order.OrderId) ? ritmGrouped[order.OrderId] : new List<RitmDto>()
            }).ToList();

            return list;
        }

        /// <summary>
        /// Obtiene una orden de computadora por OrderId.
        /// </summary>
        /// <param name="id">Id de la orden a obtener.</param>
        /// <returns>Objeto OrderComputerDTO con los datos de la orden.</returns>
        public async Task<OrderComputerDTO> OrderComputerGetByIdAsync(int id)
        {
            // Obtener la orden por su OrderId
            var order = await _dataContext.QuerySingleAsync<OrderComputer>(
                "proc_OrderComputerGetById",
                new { OrderId = id },
                commandType: CommandType.StoredProcedure
            );

            if (order == null)
            {
                return null; // Manejar caso en que no se encuentre la orden
            }

            // Obtener los RITM relacionados
            var ritms = await _dataContext.QueryAsync<RitmDto>(
                "SELECT OrderId, RitmId, RitmName FROM Ritm WHERE OrderId = @OrderId",
                new { OrderId = id },
                commandType: CommandType.Text
            );

            // Mapear el resultado a OrderComputerDTO
            return new OrderComputerDTO
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                Request = order.Request,
                Quantity = order.Quantity,
                PcTypeName = order.PcTypeName,
                UnitCost = order.UnitCost,
                TotalCost = order.TotalCost,
                ReplacedAssetTag = order.ReplacedAssetTag,
                Eta = order.Eta,
                Comments = order.Comments,
                Po = order.Po,
                Ritm = ritms.AsList()
            };
        }


        #endregion


       


    }
}
