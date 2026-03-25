using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;


namespace JARVIS.Application.Ports
{
    public interface IOrderAccessory
    {
        Task<ResponseT<OrderAccessoryCreateResponse>> Create(SaveOrderAccessoryRequest accessory);
        Task<ResponseT<OrderAccessoryCreateResponse>> Update(int id, SaveOrderAccessoryRequest accessory);
        Task<ResponseT<OrderAccessoryCreateResponse>> Delete(int id);
        Task<ResponseT<OrderAccessoryCreateResponse>> Receive(ReceiveOrderAccessoryRequest request);
        Task<ResponseList<OrderAccessoryDTO>> GetAll();
        Task<ResponseT<OrderAccessoryDTO>> GetById(int id);
    }
}
