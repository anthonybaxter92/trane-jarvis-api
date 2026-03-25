using JARVIS.Application.Ports;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;

namespace JARVIS.Application.UseCases
{
    /// <summary>
    /// GetEmployeesUseCase
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="unitOfWork"></param>
    public class GetEmployeesUseCase(ILoggerService logger, IUnitOfWork unitOfWork) : IGetEmployees
    {
        /// <summary>
        /// _logger
        /// </summary>
        private readonly ILoggerService _logger = logger;

        /// <summary>
        /// _unitOfWork
        /// </summary>
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        /// <summary>
        /// GetEmployees
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseList<EmployeeDTO>> GetEmployees()
        {
            ResponseList<EmployeeDTO> response = new();
            EmployeeDTO dto = new();

            try
            {
                // Fetch Employee from the repository
                var list = await _unitOfWork.EmployeeRepository.EmployeeGetAllAsync();
                if (list != null && list.Count > 0)
                    response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), list);
                else
                    response.update(StatusCodes.Status404NotFound, "No hay registros", new());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en GetEmployees - {ex.Message}", ex);
                response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
            }
            return response;
        }
    }
}
