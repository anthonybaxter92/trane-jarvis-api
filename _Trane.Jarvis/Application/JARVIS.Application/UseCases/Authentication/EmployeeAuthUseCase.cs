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
using JARVIS.Shared.Responses;
using Microsoft.Extensions.Options;
using System.Data;
using System.Text.Json;

namespace JARVIS.Application.UseCases
{

    /// <summary>
    /// EmployeeAuthUseCase
    /// </summary>
    public class EmployeeAuthUseCase(ILoggerService logger, IUnitOfWork unitOfWork, AppTokens appTokens, IOptions<JwtSettings> jwtSettings, ILdapAuthenticationService authService) : IEmployeeAuth
    {

        /// <summary>
        /// _logger
        /// </summary>
        private readonly ILoggerService _logger = logger;

        /// <summary>
        /// _unitOfWork
        /// </summary>
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        private readonly AppTokens _appTokens = appTokens;


        private readonly JwtSettings _jwtSettings = jwtSettings.Value;

        private readonly ILdapAuthenticationService _authService = authService;



        /// <summary>
        /// AuthenticateAsync
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseT<EmployeeAuthResponse>> AuthenticateAsync(EmployeeAuthRequest request)
        {
            ResponseT<EmployeeAuthResponse> response = new ResponseT<EmployeeAuthResponse>();
            EmployeeAuthResponse userAuthenticated = new();
            RoleDTO roleDTO = new RoleDTO() { Modules = new List<ModuleDTO>() { } };
			EmployeeAuthRequest requestEmail = new();
			EmployeeGetByEmailRequest requestByEmail = new();
			try
            {
                requestEmail.Email = request.Email;
				requestByEmail.Email = request.Email;
				var validator = new EmployeeAuthRequestValidator();
                ValidationResult result = validator.Validate(requestEmail);
                if (result.IsValid)
                {
                    bool isAuthenticated = AuthenticateUser(request.Email, request.Password);

                    if (isAuthenticated)
                    {
                        // Obtener todos los datos del usuario, incluyendo los módulos y permisos
                        var userModules = await _unitOfWork.EmployeeRepository.EmployeeGetByEmailAsync(requestByEmail);

                        //var firstUser = userModules.FirstOrDefault();
                        if (userModules == null)
                        {
                            response.update(StatusCodes.Status404NotFound, "Usuario no encontrado", new());
                            return response;
                        }

                        // Crear el objeto RoleDTO y llenar los módulos
                        roleDTO = JsonSerializer.Deserialize<RoleDTO>(userModules.RoleDetails)!;

                        // Generar los tokens
                        var accessToken = _appTokens.GenerateAccessToken(request.Email, roleDTO.RoleName, _jwtSettings.Secret, _jwtSettings.Audience, _jwtSettings.Issuer);
                        var refreshToken = _appTokens.GenerateRefreshToken();

                        // Devolver la respuesta con los datos relevantes
                        userAuthenticated.Fullname = $"{userModules.EmployeeName} {userModules.Surname}";
                        userAuthenticated.Email = userModules.Email;
                        userAuthenticated.RoleName = roleDTO.RoleName;
                        userAuthenticated.Username = userModules.Username;
                        userAuthenticated.RoleDetails = roleDTO;
                        userAuthenticated.AccessToken = accessToken;
                        userAuthenticated.RefreshToken = refreshToken;

                        response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), userAuthenticated);

                    }
                    else
                    {
                        response.update(StatusCodes.Status401Unauthorized, ReasonPhrases.GetReasonPhrase(StatusCodes.Status401Unauthorized), new());
                    }
                }
                else{
					response.update(StatusCodes.Status500, $"Error: {result.Errors[0].ErrorMessage}", new());
				}
            }
            catch (Exception ex)
            {
                response.update(StatusCodes.Status500, $"Error en la autenticación: " + ex.Message, new());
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
