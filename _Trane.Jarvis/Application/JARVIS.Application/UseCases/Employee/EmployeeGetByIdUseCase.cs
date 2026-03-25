using FluentValidation;
using FluentValidation.Results;
using JARVIS.Application.Configuration;
using JARVIS.Application.UseCases.Validators;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.LDAP.Interfaces;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Management.Application.Ports;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Employee;
using JARVIS.Shared.Responses;
using Microsoft.Extensions.Options;
using System.Data;
using System.Text.Json;

namespace JARVIS.Application.UseCases
{

	/// <summary>
	/// EmployeeGetByIdUseCase
	/// </summary>
	public class EmployeeGetByIdUseCase : IEmployeeGetById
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
		private readonly IValidator<EmployeeGetByIdRequest> _validator;

		public EmployeeGetByIdUseCase(
			ILoggerService logger,
			IUnitOfWork unitOfWork,
			IValidator<EmployeeGetByIdRequest> validator)
		{
			_unitOfWork = unitOfWork;
			_logger = logger;
			_validator = validator;
		}

		/// <summary>
		/// AuthenticateAsync
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		public async Task<ResponseT<EmployeeGetByIdResponse>> EmployeeGetByIdAsync(EmployeeGetByIdRequest request)
        {
			// Ejecuta la validación utilizando FluentValidation
			var validationResult = await _validator.ValidateAsync(request);
			if (!validationResult.IsValid)
			{
				// Lanzar una excepción con los errores de validación
				throw new ValidationException(validationResult.Errors);
			}

			ResponseT<EmployeeGetByIdResponse> response = new ResponseT<EmployeeGetByIdResponse>();
            EmployeeGetByIdResponse dto = new();
			RoleDTO role = new RoleDTO() { Modules = new List<ModuleDTO>() { } };

			try
            {
				// Obtener todos el pefril del usuario
				var employeeEntity = await _unitOfWork.EmployeeRepository.EmployeeGetByIdAsync(request.Id);
                if(employeeEntity==null)
                {
					response.update(StatusCodes.Status500, "Error el Id empleado no existe", new());
                    return response;
				}
				role = JsonSerializer.Deserialize<RoleDTO>(employeeEntity.Role)!;

                dto.EmployeeId = employeeEntity.EmployeeId;
				dto.UserName = employeeEntity.UserName;
				dto.EmployeeName = employeeEntity.EmployeeName;
				dto.Surname = employeeEntity.Surname;
				dto.Email = employeeEntity.Email;
				dto.Position = employeeEntity.Position;
                dto.RoleDetails = role;

				response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), dto);
            }
            catch (Exception ex)
            {
				response.update(StatusCodes.Status500, "Error en la autenticación: " + ex.Message, new());
            }

            return response;
        }

        /// <summary>
        /// AuthenticateUser
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        private bool AuthenticateUser(string username, string password)
        {
            try
            {
                return true;
                //if (_authService.Authenticate(username, password))
                //{
                //    return true;

                //}
                //return false;
                    //using (DirectoryEntry entry = new DirectoryEntry(ldapPath, username, password))
                    //{
                    //    // Intentar acceder al objeto nativo de AD para validar credenciales
                    //    object obj = entry.NativeObject;
                    //    return true; // Si no hay error, autenticación exitosa
                    //}
                 
            }
            catch (Exception)
            {
                return false; // Si falla, credenciales inválidas
            }
        }


    }
}
