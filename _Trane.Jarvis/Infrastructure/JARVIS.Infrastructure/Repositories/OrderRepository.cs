using Azure.Core;
using Dapper;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports.Repositories;
using JARVIS.Infrastructure.MSSQL;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.Repositories;

public partial class OrderRepository : IOrderRepository
{
  

    #region procedures


    private const string proc_OrderAccessoryInsert = "proc_OrderAccessoryInsert";

    private const string proc_OrderAccessoryUpdate = "proc_OrderAccessoryUpdate";
    
    private const string proc_OrderAccessoryGetAll = "proc_OrderAccessoryGetAll";
    private const string proc_OrderAccessoryGetById = "proc_OrderAccessoryGetById";
    private const string proc_AccessoryInsert = "proc_AccessoryInsert";
	#endregion



	#region OrderAccessory
	///// <summary>
	///// OrderAccessoryGetAllAsync
	///// </summary>
	///// <returns></returns>
	//public async Task<List<OrderAccessoryDTO>> OrderAccessoryGetAllAsync()
	//{
	//	var query = await _dataContext.QueryAsync<OrderAccessoryDTO>(proc_OrderAccessoryGetAll);
	//	return query.AsList();
	//}

	//public async Task<List<OrderAccessoryDTO>> GetSingleAccessoryOrderAsync(int id)
	//{
	//	var query = await _dataContext.QueryAsync<OrderAccessoryDTO>(proc_OrderAccessoryGetById);
	//	return query.AsList();
	//}
	public async Task<OrderAccessoryDTO> OrderAccessoryGetById(int id)
	{
		var query = await _dataContext.QueryAsync<OrderAccessoryDTO>(proc_OrderAccessoryGetById, new { OrderId = id });
		return query.FirstOrDefault()!;
	}


	public async Task OrderAccessoryInsertAsync(OrderAccessory order)
    {
        var parameters = new
        {
            order.OrderId,
            order.Applicant,
            order.ApplicantUser,
            order.DateRequested,
            order.Ritm,
            order.RequestCoupa,
            order.ProviderName,
            order.ArticleId,
            order.Quantity,
            order.UnitCost,
            order.TotalCost,
            order.Comments,
            order.Cpo,
            order.CreatedAt

        };
        await _dataContext.ExecuteAsync(proc_OrderAccessoryInsert, parameters);
    }

    public async Task<OrderAccessoryCreateResponse> AddNewAccessoryItemAsync(ReceiveOrderAccessoryRequest request)
    {
        var query = await _dataContext.ExecuteAsync(proc_AccessoryInsert, request);
        return new OrderAccessoryCreateResponse();
    }

    //public async Task<int> UpdateAsync(OrderComputer order, List<RitmDto> ritmList)
    public async Task UpdateOrderAccessoryAsync(OrderAccessory order)
    {
        var parameters = new
        {
            order.OrderId,
            order.Applicant,
            order.ApplicantUser,
            order.DateRequested,
            order.Ritm,
            order.RequestCoupa,
            order.ProviderName,
            order.ArticleId,
            order.Quantity,
            order.UnitCost,
            order.TotalCost,
            order.Comments,
            order.Cpo

        };

        // Ejecutar el procedimiento almacenado para actualizar la orden
        await _dataContext.ExecuteAsync(proc_OrderAccessoryUpdate, parameters);


    }


    public async Task<List<OrderAccessoryDTO>> OrderAccessoryGetAllAsync()
    {

        // Obtener todas las órdenes de la base de datos
        var orders = await _dataContext.QueryAsync<OrderAccessoryDTO>("proc_OrderAccessoryGetAll");


        // Mapear las órdenes a AccessoryOrderResponse y agregar los RITM correspondientes
        List<OrderAccessoryDTO> list = orders.Select(order => new OrderAccessoryDTO
        {
            OrderId = order.OrderId,
            Applicant = order.Applicant,
            ApplicantUser = order.ApplicantUser,
            DateRequested = order.DateRequested,
            Ritm = order.Ritm,
            RequestCoupa = order.RequestCoupa,
            ProviderName = order.ProviderName,
            ArticleName = order.ArticleName,
            Quantity = order.Quantity,
            UnitCost = order.UnitCost,
            TotalCost = order.TotalCost,
            Comments = order.Comments,
            Cpo = order.Cpo

        }).ToList();

        return list;
    }

    /// <summary>
    /// Obtiene una orden de computadora por OrderId.
    /// </summary>
    /// <param name="id">Id de la orden a obtener.</param>
    /// <returns>Objeto OrderAccessoryDTO con los datos de la orden.</returns>
    public async Task<OrderAccessoryDTO> OrderAccessoryGetByIdAsync(int id)
    {
        // Obtener la orden por su OrderId
        var order = await _dataContext.QuerySingleAsync<OrderAccessoryDTO>(
            "proc_OrderAccessoryGetById",
            new { OrderId = id },
            commandType: CommandType.StoredProcedure
        );

        if (order == null)
        {
            return null; // Manejar caso en que no se encuentre la orden
        }

      

        // Mapear el resultado a OrderAccessoryDTO
        return new OrderAccessoryDTO
        {
            OrderId = order.OrderId,
            Applicant = order.Applicant,
            ApplicantUser = order.ApplicantUser,
            DateRequested = order.DateRequested,
            Ritm = order.Ritm,
            RequestCoupa = order.RequestCoupa,
            ProviderName = order.ProviderName,
            ArticleName = order.ArticleName,
            Quantity = order.Quantity,
            UnitCost = order.UnitCost,
            TotalCost = order.TotalCost,
            Comments = order.Comments,
            Cpo = order.Cpo
        };
    }



    #endregion
}
