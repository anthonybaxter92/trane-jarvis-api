using JARVIS.Application.Ports;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;

namespace JARVIS.Application.UseCases;

/// <summary>
/// OrderAccessoryUseCase
/// </summary>
public class OrderAccessoryUseCase : IOrderAccessory
{
    private readonly ILoggerService _logger;
    private readonly IUnitOfWork _unitOfWork;

    public OrderAccessoryUseCase(ILoggerService logger, IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

	/// <summary>
	/// Create
	/// </summary>
	/// <param name="accessory"></param>
	/// <returns></returns>
	public async Task<ResponseT<OrderAccessoryCreateResponse>> Create(SaveOrderAccessoryRequest accessory)
    {
        var response = new ResponseT<OrderAccessoryCreateResponse>();

		try
        {
			// Simulando la creación de una orden de accesorio
			//var newOrder = new OrderAccessoryResponse { OrderId = new Random().Next(100, 999) };
			//OrderAccessoryCreateResponse newOrder =
			//						await _unitOfWork.OrderRepository.OrderAccessoryInsertAsync(accessory);
   //         await _unitOfWork.Commit();
			//response.update(StatusCodes.Status200OK, "Se ha generado la orden", newOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al crear orden de accesorio: {ex.Message}", ex);
            response.update(StatusCodes.Status500, $"Error interno: {ex.Message}", new OrderAccessoryCreateResponse());
        }
        return response;
    }

	/// <summary>
	/// Update
	/// </summary>
	/// <param name="id"></param>
	/// <param name="accessory"></param>
	/// <returns></returns>
	public async Task<ResponseT<OrderAccessoryCreateResponse>> Update(int id, SaveOrderAccessoryRequest accessory)
    {
        var response = new ResponseT<OrderAccessoryCreateResponse>();
        try
        {
            // Simulando la actualización de la orden de accesorio
            var updatedOrder = new OrderAccessoryCreateResponse { OrderId = id };
            response.update(StatusCodes.Status200OK, "Se ha actualizado la orden", updatedOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al actualizar la orden de accesorio: {ex.Message}", ex);
            response.update(StatusCodes.Status500, $"Error interno: {ex.Message}", new OrderAccessoryCreateResponse());
        }
        return response;
    }

	/// <summary>
	/// Delete
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public async Task<ResponseT<OrderAccessoryCreateResponse>> Delete(int id)
    {
        var response = new ResponseT<OrderAccessoryCreateResponse>();
        try
        {
            // Simulando la eliminación de la orden de accesorio
            var deletedOrder = new OrderAccessoryCreateResponse { OrderId = id };
            response.update(StatusCodes.Status200OK, "Se ha eliminado la orden", deletedOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al eliminar la orden de accesorio: {ex.Message}", ex);
            response.update(StatusCodes.Status500, $"Error interno: {ex.Message}", new OrderAccessoryCreateResponse());
        }
        return response;
    }

	/// <summary>
	/// Receive
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	public async Task<ResponseT<OrderAccessoryCreateResponse>> Receive(ReceiveOrderAccessoryRequest request)
    {
        var response = new ResponseT<OrderAccessoryCreateResponse>();
        try
        {
            // Simulando el recibo de un accesorio
            var receivedOrder = new OrderAccessoryCreateResponse { OrderId = new Random().Next(100, 999) };

            response.update(StatusCodes.Status200OK, "Se ha recibido el accesorio", receivedOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al recibir orden de accesorio: {ex.Message}", ex);
            response.update(StatusCodes.Status500, $"Error interno: {ex.Message}", new OrderAccessoryCreateResponse());
        }
        return response;
    }

	/// <summary>
	/// GetAll
	/// </summary>
	/// <returns></returns>
	public async Task<ResponseList<OrderAccessoryDTO>> GetAll()
    {
        var response = new ResponseList<OrderAccessoryDTO>();
        try
        {
			List<OrderAccessoryDTO> orders = await _unitOfWork.OrderRepository.OrderAccessoryGetAllAsync();
			response.update(StatusCodes.Status200OK, "Órdenes obtenidas correctamente", orders);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener órdenes de accesorios: {ex.Message}", ex);
            response.update(StatusCodes.Status500, $"Error interno: {ex.Message}", new List<OrderAccessoryDTO>());
        }
        return response;
    }

	/// <summary>
	/// GetById
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public async Task<ResponseT<OrderAccessoryDTO>> GetById(int id)
    {
        var response = new ResponseT<OrderAccessoryDTO>();
        try
        {
            // Simulando obtener una orden por ID
            var order = new OrderAccessoryDTO { OrderId = id, Applicant = "user1", ApplicantUser = "User A", DateRequested = DateTime.Now, Ritm = "RITM001", RequestCoupa = "COUPA001", ProviderName = "Provider 1", ArticleName = "Article 1", Quantity = 2, UnitCost = 100, TotalCost = 200, Comments = "Test", Cpo = "CPO001" };
            response.update(StatusCodes.Status200OK, "Orden obtenida correctamente", order);
			// Simulando obtener una orden por ID
			//var order = new OrderAccessoryDTO { OrderId = id, Applicant = "user1", ApplicantUser = "User A", DateRequested = DateTime.Now, RITM = "RITM001", RequestCoupa = "COUPA001", ProviderName = "Provider 1", ArticleName = "Article 1", Quantity = 2, UnitCost = 100, TotalCost = 200, Comments = "Test", CPO = "CPO001" };
			// OrderAccessoryDTO order = await _unitOfWork.OrderRepository.OrderAccessoryGetById(id);
			// response.update(StatusCodes.Status200OK, "Orden obtenida correctamente", order);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener la orden de accesorio: {ex.Message}", ex);
            response.update(StatusCodes.Status500, $"Error interno: {ex.Message}", new OrderAccessoryDTO());
        }
        return response;
    }
}



/// <summary>
/// OrderAccessoryUseCase
/// </summary>
/// <param name="logger"></param>
/// <param name="unitOfWork"></param>
//public class OrderAccessoryUseCase(ILoggerService logger, IUnitOfWork unitOfWork) : IOrderAccessory
//{
//    /// <summary>
//    /// _logger
//    /// </summary>
//    private readonly ILoggerService _logger = logger;

//    /// <summary>
//    /// _unitOfWork
//    /// </summary>
//    private readonly IUnitOfWork _unitOfWork = unitOfWork;

//    public async Task<ResponseList<OrderAccessoryDTO>> GetAccessoryOrdersList(ReadOrderAccessoryRequest accessory)
//    {
//        ResponseList<OrderAccessoryDTO> response = new();
//        List<OrderAccessoryDTO> orders;

//        try
//        {
//            orders = await _unitOfWork.OrderRepository.OrderAccessoryGetAllAsync(accessory);
//            if (orders != null && orders.Count > 0)
//            {
//                response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), orders);
//            }
//            else
//            {
//                response.update(StatusCodes.Status404NotFound, "No hay registros", new());
//            }
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError($"Error al obtener ordenes de compras de accesorios: {ex.Message}", ex);
//            response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
//        }
//        return response;
//    }

//    public async Task<ResponseList<OrderAccessoryDTO>> GetSingleAccessoryOrder(ReadOrderAccessoryRequest accessory)
//    {
//        ResponseList<OrderAccessoryDTO> response = new();
//        List<OrderAccessoryDTO> orders;

//        try
//        {
//            orders = await _unitOfWork.OrderRepository.GetSingleAccessoryOrderAsync(accessory);
//            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), orders);
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError($"Error al obtener el artículo: {ex.Message}", ex);
//            response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
//        }

//        return response;
//    }

//    public async Task<ResponseT<OrderAccessoryResponse>> AddNewAccessoryOrder(OrderAccessoryRequest accesory)
//    {
//        ResponseT<OrderAccessoryResponse> response = new();
//        OrderAccessoryResponse accesories;

//        try
//        {
//            accesories = await _unitOfWork.OrderRepository.OrderAccessoryInsertAsync(accesory);
//            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), accesories);
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError($"Error al guardar artículo: {ex.Message}", ex);
//            response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
//        }

//        return response;
//    }


//public async Task<ResponseT<OrderAccessoryReceiveResponse>> Receive(OrderAccessoryReceiveRequest request)
//{
//    ResponseT<OrderAccessoryReceiveResponse> response = new();
//    OrderAccessoryReceiveResponse accesories;

//    try
//    {
//        accesories = await _unitOfWork.OrderRepository.AddNewAccessoryItemAsync(request);
//        response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), accesories);
//    }
//    catch (Exception ex)
//    {
//        _logger.LogError($"Error al guardar artículo: {ex.Message}", ex);
//        response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
//    }

//    return response;
//}
//}
