using JARVIS.Application.Ports;
using JARVIS.Application.Ports.Employee;
using JARVIS.Management.Application.Ports;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Employee;
using Microsoft.AspNetCore.Mvc;

namespace JARVIS.Infrastructure.ApiService.Endpoints;

/// <summary>
/// EmployeeEndpoints
/// </summary>
public static class EmployeeEndpoints
{
	/// <summary>
	/// MapEmployeeEndpoints
	/// </summary>
	/// <param name="app"></param>
	public static void MapEmployeeEndpoints(this WebApplication app)
	{
		app.MapGet("/employees", async ([FromServices] IGetEmployees useCase) =>
		{
			var result = await useCase.GetEmployees();
			return Results.Ok(result);

		}).WithName("GetEmployees").WithOpenApi().WithTags("Employees");

		app.MapPost("/employees", async (IEmployeeCreate employeeUseCase, EmployeeCreateRequest employee) =>
		{
			var result = await employeeUseCase.EmployeeCreate(employee);
			return Results.Ok(result);
		}).WithName("CreateEmployee").WithOpenApi().WithTags("Employees");

		app.MapPut("/employees", async (IEmployeeUpdate employeeUseCase, EmployeeUpdateRequest employee) =>
		{
			
			var result = await employeeUseCase.EmployeeUpdate(employee);
			return Results.Ok(result);
		}).WithName("UpdateEmployee").WithOpenApi().WithTags("Employees");

        app.MapGet("/employees/{id}", async (IEmployeeGetById employeeUseCase, int id) =>
        {
            var result = await employeeUseCase.EmployeeGetByIdAsync(new EmployeeGetByIdRequest { Id = id });
            return Results.Ok(result);
        }).WithName("GetEmployeeById").WithOpenApi().WithTags("Employees");

		app.MapDelete("/employees/{id}", async ([FromServices] IEmployeeDelete employeeUseCase, int id) =>
		{
			var result = await employeeUseCase.EmployeeDelete(new EmployeeDeleteRequest { EmployeeId = id, DeletedAt = null });
			return Results.Ok(result);
		}).WithName("DeleteEmployee").WithOpenApi().WithTags("Employees");
	}
}
