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

public partial class NotifyRepository : INotifyRepository
{
    /// <summary>
    /// DataContext
    /// </summary>
    private readonly DataContext _dataContext;


    /// <summary>
    /// OrderRepository
    /// </summary>
    /// <param name="_context"></param>
    public NotifyRepository(DataContext _context) { _dataContext = _context; }

    private const string proc_OrderComputerWithNoPO = "proc_OrdersComputerWithNoPO";

    private const string proc_OrdersComputerWithNoAttachment = "proc_OrdersComputerWithNoAttachment";

    private const string proc_OrdersComputerWithExpiredContract = "proc_OrdersComputerWithExpiredContract";

    private const string proc_NotificationsOrderComputerSent = "proc_NotificationsOrderComputerSent";
    
    public async Task<List<OrderComputerDTO>> GetVoidOfPoOrders()
    {
        var orders = await _dataContext.QueryAsync<OrderComputerDTO>(proc_OrderComputerWithNoPO);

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
                Po = order.Po
            }).ToList();

        return list;
    }
    
    public async Task<List<OrderComputerDTO>> GetVoidOfAttachmentOrders()
    {
        var orders = await _dataContext.QueryAsync<OrderComputerDTO>(proc_OrdersComputerWithNoAttachment);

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
                Po = order.Po
            }).ToList();

        return list;
    }

    public Task<List<OrderComputerDTO>> GetExpiredContractOrders()
    {
        throw new NotImplementedException();
    }

}