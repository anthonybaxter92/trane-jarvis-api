using JARVIS.Application.Ports;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases
{
    public class GetDashboardUseCase(ILoggerService logger, IUnitOfWork unitOfWork) : IGetDashboard
    {
        private readonly ILoggerService _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ResponseT<DashboardResponse>> GetDashboardAsync()
        {
            ResponseT<DashboardResponse> response = new();
            DashboardResponse dto = new();

            try
            {
                // Obtener compras desde OrdersRepository
                //var orders = await _unitOfWork.OrderRepository.GetAllAsync();
                //dto.ComprasTi = new ChartDataDTO
                //{
                //    Categories = orders.Select(o => o.OrderId.ToString()).ToList(),
                //    Series = new List<SeriesDataDTO>
                //    {
                //        new SeriesDataDTO
                //        {
                //            Name = "Total de Órdenes",
                //            Data = orders.Select(o => 1).ToList()
                //        }
                //    }
                //};

                // Obtener computadoras desde ItemRepository
                //var computers = await _unitOfWork.ItemRepository.GetAllAsync();
                //dto.Computadoras = new ComputadorasDataDTO
                //{
                //    Categories = computers.Select(c => c.PlantId.ToString()).Distinct().ToList(),
                //    Series = new List<SeriesDataDTO>
                //    {
                //        new SeriesDataDTO
                //        {
                //            Name = "Total de Computadoras por Planta",
                //            Data = computers.GroupBy(c => c.PlantId).Select(g => g.Count()).ToList()
                //        }
                //    },
                //    Highlight = new HighlightDataDTO
                //    {
                //        Month = DateTime.UtcNow.ToString("MMMM"),
                //        Value = computers.Count
                //    }
                //};

                //// Obtener asignaciones desde AssignmentsRepository
                //var assignments = await _unitOfWork.AssignmentRepository.GetAllAsync();
                //dto.Asignaciones = new ChartDataDTO
                //{
                //    Categories = assignments.Select(a => a.AssignmentDate.ToString("yyyy-MM"))
                //        .Distinct().ToList(),
                //    Series = new List<SeriesDataDTO>
                //    {
                //        new SeriesDataDTO
                //        {
                //            Name = "Total de Asignaciones",
                //            Data = assignments.GroupBy(a => a.AssignmentDate.ToString("yyyy-MM"))
                //                              .Select(g => g.Count()).ToList()
                //        }
                //    }
                //};

                response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), dto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener datos del dashboard: {ex.Message}", ex);
                response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
            }

            return response;
        }

    }
   

}

