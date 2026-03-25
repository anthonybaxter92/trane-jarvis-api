using Microsoft.AspNetCore.Mvc;
using JARVIS.Application.Ports;
using JARVIS.Domain.Ports.Repositories;
using JARVIS.Shared.Requests;

namespace JARVIS.Infrastructure.ApiService.Endpoints.Notifications
{
    /// <summary>
    /// NotificationsEndpoints
    /// </summary>
    public static class NotificationEndpoints
    {
        public static void MapCatalogsEndpoints(this WebApplication app)
        {
            app.MapGet("/send-computer-alerts", async ([FromServices] INotification notifyUseCase) =>
            {
                var result  = await notifyUseCase.RunComputerService();

                return Results.Ok(result);

            }).WithName("SentComputerAlerts").WithOpenApi().WithTags("Notify");

            app.MapGet("/send-accesory-alerts", async ([FromServices] INotification notifyUseCase) =>
            {
                var result  = await notifyUseCase.RunAccesoryService();

                return Results.Ok(result);

            }).WithName("SentAccesoryAlerts").WithOpenApi().WithTags("Notify");

            app.MapGet("/send-alerts-computer", async ([FromServices] INotification notifyUseCase) =>
            {
                var result  = await notifyUseCase.RunAssignmetService();

                return Results.Ok(result);

            }).WithName("SentAssignmetAlerts").WithOpenApi().WithTags("Notify");
        }
    }
}
