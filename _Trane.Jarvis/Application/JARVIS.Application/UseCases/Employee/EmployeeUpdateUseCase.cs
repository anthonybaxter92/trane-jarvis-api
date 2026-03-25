using JARVIS.Application.Ports.Employee;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses.Employee;
using JARVIS.Shared.Requests.Employee;
using JARVIS.Application.UseCases.Validators;
using FluentValidation.Results;
using FluentValidation;

namespace JARVIS.Application.UseCases;
/// <summary>
/// EmployeeUpdateUseCase
/// </summary>
/// <param name="logger"></param>
/// <param name="unitOfWork"></param>
public class EmployeeUpdateUseCase: IEmployeeUpdate
{
	/// <summary>
	/// _unitOfWork
	/// </summary>
	private readonly IUnitOfWork _unitOfWork;

	/// <summary>
	/// _logger
	/// </summary>
	private readonly ILoggerService _logger;

	/// <summary>
	/// _validator
	/// </summary>
	private readonly IValidator<EmployeeUpdateRequest> _validator;

	public EmployeeUpdateUseCase(
		ILoggerService logger,
		IUnitOfWork unitOfWork,
		IValidator<EmployeeUpdateRequest> validator)
	{
		_unitOfWork = unitOfWork;
		_logger = logger;
		_validator = validator;
	}
	/// <summary>
	/// EmployeeUpdate
	/// </summary>
	/// <param name="request"></param>
	/// <returns></returns>
	public async Task<ResponseT<EmployeeUpdateResponse>> EmployeeUpdate(EmployeeUpdateRequest request)
	{
		// Ejecuta la validación utilizando FluentValidation
		var validationResult = await _validator.ValidateAsync(request);
		if (!validationResult.IsValid)
		{
			// Lanzar una excepción con los errores de validación
			throw new ValidationException(validationResult.Errors);
		}

		ResponseT<EmployeeUpdateResponse> response = new();
		try
		{
			// Fetch employee from the repository
			await _unitOfWork.EmployeeRepository.EmployeeUpdateAsync(request);
            await this._unitOfWork.Commit();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), new());
        }
        catch (Exception ex)
		{
			_logger.LogError($"Error al actualizar el registro: EmployeeUpdate - {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
	}
}
