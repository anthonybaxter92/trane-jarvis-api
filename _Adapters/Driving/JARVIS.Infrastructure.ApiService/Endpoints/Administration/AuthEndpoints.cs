using JARVIS.Application.Ports;
using JARVIS.Management.Application.Ports;
using JARVIS.Shared.Requests;

namespace JARVIS.Infrastructure.ApiService.Endpoints;
/// <summary>
/// AuthEndpoints
/// </summary>
public static class AuthEndpoints
{
	/// <summary>
	/// MapAuthEndpoints
	/// </summary>
	/// <param name="app"></param>
	public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/login", async (IEmployeeAuth userAuthUseCase, EmployeeAuthRequest user) =>
        {
            var result = await userAuthUseCase.AuthenticateAsync(user);
            return Results.Ok(result);
        }).WithName("Login").WithOpenApi().WithTags("Employees");
    }
}
