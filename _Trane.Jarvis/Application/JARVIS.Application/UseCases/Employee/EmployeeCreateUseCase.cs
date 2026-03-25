using JARVIS.Application.Ports.Employee;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses.Employee;
using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.DTOs;

using JARVIS.Domain.Entities;
using FluentValidation;

namespace JARVIS.Application.UseCases;

/// <summary>
/// EmployeeCreateUseCase
/// </summary>
/// <param name="logger"></param>
/// <param name="unitOfWork"></param>
public class EmployeeCreateUseCase : IEmployeeCreate
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoggerService _logger;
    private readonly IValidator<EmployeeCreateRequest> _validator;

    public EmployeeCreateUseCase(
        ILoggerService logger,
        IUnitOfWork unitOfWork,
        IValidator<EmployeeCreateRequest> validator)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _validator = validator;
    }

    public async Task<ResponseT<EmployeeCreateResponse>> EmployeeCreate(EmployeeCreateRequest request)
    {
        // Ejecuta la validación utilizando FluentValidation
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            // Lanzar una excepción con los errores de validación
            throw new ValidationException(validationResult.Errors);
        }

        ResponseT<EmployeeCreateResponse> response = new();
        try
        {
            Employee entity = new Employee
            {
                EmployeeName = request.EmployeeName,
                Surname = request.Surname,
                Username = request.Email.Split('@')[0],
                Email = request.Email,
                DeletedAt = null,
                Position = request.Position,
                RoleId = request.RoleId
            };

            await _unitOfWork.EmployeeRepository.EmployeeInsertAsync(entity);
            await _unitOfWork.Commit();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), new());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al guardar nuevo registro: {ex.Message}", ex);
            response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
        }

        return response;
    }
}
