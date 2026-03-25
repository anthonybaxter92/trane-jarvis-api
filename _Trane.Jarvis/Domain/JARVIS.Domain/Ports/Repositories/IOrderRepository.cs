using JARVIS.Domain.Entities;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Domain.Ports.Repositories
{
    /// <summary>
    /// IOrderRepository
    /// </summary>
    public interface IOrderRepository
    {

        /// <summary>
        /// GenerateNewOrderAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<int> GenerateNewOrderAsync(Order entity);

        /// <summary>
        /// ReceiveOrderAsync
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="isPartial"></param>
        /// <returns></returns>
        Task ReceiveOrderAsync(int orderId, bool isPartial);

        /// <summary>
        /// CancelOrderAsync
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task CancelOrderAsync(int orderId);

        /// <summary>
        /// AddOrderComputerAsync
        /// </summary>
        /// <param name="order"></param>
        /// <param name="ritmList"></param>
        /// <returns></returns>
        Task<int> AddOrderComputerAsync(OrderComputer order, List<RitmDto> ritmList);

        /// <summary>
        /// UpdateOrderComputerAsync
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="ritmList"></param>
        /// <returns></returns>
        Task UpdateOrderComputerAsync(OrderComputer entity, List<RitmDto> ritmList);

        /// <summary>
        /// OrderComputerGetAllAsync
        /// </summary>
        /// <returns></returns>
        Task<List<OrderComputerDTO>> OrderComputerGetAllAsync();

        /// <summary>
        /// OrderComputerGetByIdAsync
        /// </summary>
        /// <returns></returns>
        Task<OrderComputerDTO> OrderComputerGetByIdAsync(int id);





		/// <summary>
		/// OrderAccessoryInsertAsync
		/// </summary>
		/// <param name="accesory"></param>
		/// <returns></returns>
		Task OrderAccessoryInsertAsync(OrderAccessory accesory);

		/// <summary>
		/// OrderAccessoryGetAllAsync
		/// </summary>
		/// <returns></returns>
		Task<List<OrderAccessoryDTO>> OrderAccessoryGetAllAsync();

		/// <summary>
		/// OrderAccessoryGetById
		/// </summary>
		/// <returns></returns>
		Task<OrderAccessoryDTO> OrderAccessoryGetById(int id);
		
		//Task<List<OrderAccessoryDTO>> GetSingleAccessoryOrderAsync(OrderAccessoryReadRequest accessory);
        Task<OrderAccessoryCreateResponse> AddNewAccessoryItemAsync(ReceiveOrderAccessoryRequest request);

        Task UpdateOrderAccessoryAsync(OrderAccessory order);


        /// <summary>
        /// OrderAccessoryGetByIdAsync
        /// </summary>
        /// <returns></returns>
        Task<OrderAccessoryDTO> OrderAccessoryGetByIdAsync(int id);

    }
}
