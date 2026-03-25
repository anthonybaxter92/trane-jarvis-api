using JARVIS.Application.Ports;
using JARVIS.Application.UseCases.Notification;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;

namespace JARVIS.Application.UseCases;

/// <summary>
/// CatalogUseCase
/// </summary>
public class NotificationUseCase(ILoggerService logger, IUnitOfWork unitOfWork, INotificationFormatStrategyFactory notificationFormatStrategyFactory) : INotification
{

	/// <summary>
	/// _logger
	/// </summary>
	private readonly ILoggerService _logger = logger;

	/// <summary>
	/// _unitOfWork
	/// </summary>
	private readonly IUnitOfWork _unitOfWork = unitOfWork;

	private readonly INotificationFormatStrategyFactory _notificationFormatStrategyFactory = notificationFormatStrategyFactory;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<ResponseT<NotifyLogResponse>> RunComputerService()
	{
		ResponseT<NotifyLogResponse> response = new();
		NotifyLogResponse dto;

		try
		{

            //revisar si hay emails pendientes

			

            //Query para revisar si hay Missing PO
            //select Data1 from OrderComputer where po is null or trim(po) ='' and CreatedAt < GETDATE()-2 and statusorder in (PEndiente, pendiente parcial)
            //Obtiene pendientes, aqui va a ir a una tabla para verificar que correos debe enviar, en este caso seria uno de tipo ComputerMissingPO y se trae sus datos, revisar si es en un query o usar varios
            //dto = await _unitOfWork.NotifyRepository.SendEmailContractAlert();
            //var data = await _unitOfWork.
            var data1 = "{ordercomputer:datos}";

            

            //simula que son de tipo ComputerMissingPO
            MailingFormatTypeEnum pendientes1 = MailingFormatTypeEnum.ComputerMissingPO;


            // Se decide qu� estrategia usar, en este caso seria de tipo ComputerMissingPO, va y hacer string format al html con los datos.
            var strategy = _notificationFormatStrategyFactory.CreateStrategy(pendientes1);

            // Ejecutar la estrategia seleccionada
            var resultMessage = await strategy.Execute(data1);

            //insert  notification (tipoMissionPO, data1, 1)

            //solo insertar si hubo error
            //insert  notification (tipoMissionPO, data1, 0)





            await _unitOfWork.Commit();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), new());
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
	}

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<ResponseT<NotifyLogResponse>> RunAccesoryService()
	{
		ResponseT<NotifyLogResponse> response = new();
		List<NotifyLogResponse> notification;

		/*try
		{
            notification = await _unitOfWork.NotifyRepository.();
			response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), notification);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}*/

		return response;
	}

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<ResponseT<NotifyLogResponse>> RunAssignmetService()
	{
		ResponseT<NotifyLogResponse> response = new();
		List<NotifyLogResponse> notification;

		/*try
		{
            notification = await _unitOfWork.NotifyRepository.SendEmailContractAlert();
			response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), notification);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}*/

		return response;
	}
}