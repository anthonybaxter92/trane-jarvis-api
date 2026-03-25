using JARVIS.Domain.Entities;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Enums;
using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Ports.Repositories;

public interface INotifyRepository
{
    Task<List<OrderComputerDTO>> GetVoidOfPoOrders();

    Task<List<OrderComputerDTO>> GetVoidOfAttachmentOrders();

    Task<List<OrderComputerDTO>> GetExpiredContractOrders();
}