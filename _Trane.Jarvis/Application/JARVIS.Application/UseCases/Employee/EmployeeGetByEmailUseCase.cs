using FluentValidation;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Management.Application.Ports;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.Responses;
using System.Text.Json;

namespace JARVIS.Application.UseCases;

/// <summary>
/// EmployeeGetByEmailUseCase
/// </summary>
/// <param name="logger"></param>
/// <param name="unitOfWork"></param>
public class EmployeeGetByEmailUseCase : IEmployeeGetByEmail
{
	/// <summary>
	/// _logger
	/// </summary>
	private readonly ILoggerService _logger;

	/// <summary>
	/// _unitOfWork
	/// </summary>
	private readonly IUnitOfWork _unitOfWork;

	/// <summary>
	/// _validator
	/// </summary>
	private readonly IValidator<EmployeeGetByEmailRequest> _validator;

	public EmployeeGetByEmailUseCase(
		ILoggerService logger,
		IUnitOfWork unitOfWork,
		IValidator<EmployeeGetByEmailRequest> validator)
	{
		_unitOfWork = unitOfWork;
		_logger = logger;
		_validator = validator;
	}

	/// <summary>
	/// GetEmployeeProfileEmail
	/// </summary>
	/// <param name="email"></param>
	/// <returns></returns>
	public async Task<ResponseT<EmployeeGetByEmailResponse>> EmployeeGetByEmail(EmployeeGetByEmailRequest request)
	{
		// Ejecuta la validación utilizando FluentValidation
		var validationResult = await _validator.ValidateAsync(request);
		if (!validationResult.IsValid)
		{
			// Lanzar una excepción con los errores de validación
			throw new ValidationException(validationResult.Errors);
		}

		ResponseT<EmployeeGetByEmailResponse> response = new();
		EmployeeGetByEmailResponse dto = new();
		RoleDTO role = new RoleDTO() { Modules = new List<ModuleDTO>() { } };

		try
		{
			// Fetch Employee from the repository
			var employeeEntities = await _unitOfWork.EmployeeRepository.EmployeeGetByEmailAsync(request);
			if(employeeEntities != null)
			{
				var entitiy =  employeeEntities;

				// Update response with the fetched Employee
				response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), dto);
			}
			else
			{
				response.update(StatusCodes.Status500, "No existe Correo", new());
			}

		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al obtener registro: GetEmployeeProfile - {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}
		return response;
	}
}
