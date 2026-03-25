using JARVIS.Shared.Enums;
using JARVIS.Shared.Responses;
using static JARVIS.Infrastructure.ApiService.Endpoints.EquipmentEndpoints;

namespace JARVIS.Infrastructure.ApiService.Endpoints
{

    public static class ReportingEndpoints
    {
        /// <summary>
        /// MapReportingEndpoints
        /// </summary>
        /// <param name="app"></param>
        public static void MapReportingEndpoints(this WebApplication app)
        {
            app.MapGet("/dashboard", () =>
            {
                // Creación del DTO con los datos requeridos
                DashboardResponse dto = new()
                {
                    InventoryData = new InventoryDataDTO
                    {
                        Categories = new List<string>
                {
                    "En uso", "Disponible", "Depot", "Reservado", "Mantenimiento",
                    "Retirado", "Pendiente", "Perdido", "Robado", "Baja", "No regresado"
                },
                        Series = new List<InventorySeriesDTO>
                {
                    new InventorySeriesDTO
                    {
                        Name = "Status",
                        Data = new List<int> { 30, 40, 35, 50, 49, 55, 70, 91, 125, 45, 80 }
                    }
                }
                    }
                };

                // Creación de la respuesta genérica
                ResponseT<DashboardResponse> response = new();
                response.update(
                    Shared.Enums.StatusCodes.Status200OK,
                    ReasonPhrases.GetReasonPhrase(Shared.Enums.StatusCodes.Status200OK),
                    dto
                );

                return Results.Ok(response);
            })
            .WithName("Dashboard")
            .WithOpenApi()
            .WithTags("Reporting");
        }

    }


    public class DashboardResponse
    {
        public InventoryDataDTO InventoryData { get; set; }

        public object OrdersData { get; set; }
        public object AssignmentData { get; set; }

    }

    public class InventoryDataDTO
    {
        public List<string> Categories { get; set; }
        public List<InventorySeriesDTO> Series { get; set; }
    }

    public class InventorySeriesDTO
    {
        public string Name { get; set; }
        public List<int> Data { get; set; }
    }


}