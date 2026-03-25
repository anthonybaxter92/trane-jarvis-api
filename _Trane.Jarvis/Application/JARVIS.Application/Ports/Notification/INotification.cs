using JARVIS.Domain.Entities;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Requests;

namespace JARVIS.Application.Ports;

public interface INotification
{
	Task<ResponseT<NotifyLogResponse>> RunComputerService();

	Task<ResponseT<NotifyLogResponse>> RunAccesoryService();

    Task<ResponseT<NotifyLogResponse>> RunAssignmetService();
}