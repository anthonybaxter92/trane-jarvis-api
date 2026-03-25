using Microsoft.AspNetCore.Mvc;
using JARVIS.Application.Ports;
using JARVIS.Domain.Ports.Repositories;
using JARVIS.Shared.Requests;

namespace JARVIS.Infrastructure.ApiService.Endpoints;

/// <summary>
/// SurveysEndpoints
/// </summary>
public static class CatalogsEndpoints
{

	/// <summary>
	/// MapItemsEndpoints
	/// </summary>
	/// <param name="app"></param>
	public static void MapCatalogsEndpoints(this WebApplication app)
    {
        app.MapGet("/catalog-types", async ([FromServices] ICatalog catalogUseCase) =>
        {
            var result  = await catalogUseCase.GetCatalogs();

            return Results.Ok(result);

        }).WithName("GetCatalogTypes").WithOpenApi().WithTags("Catalogs");



        //app.MapGet("/catalogs", async ([FromServices] ICatalog catalogUseCase, string catalogName) =>
        //{
        //    var result = await catalogUseCase.GetCatalogs();

        //    return Results.Ok(result);

        //}).WithName("GetCatalogDetailsByCatalogName").WithOpenApi().WithTags("Catalogs");







        //app.MapGet("/subcatalogs", async ([FromServices] ICatalog catalogUseCase) =>
        //{
        //    var result  = await catalogUseCase.GetSubCatalogs();

        //    return Results.Ok(result);

        //}).WithName("GetSubCatalogs").WithOpenApi().WithTags("Catalogs");

        //app.MapGet("/catalogs/{id}", async (ICatalog catalogUseCase, int id) =>
        //{
        //    var result = await catalogUseCase.RetriveCatalog(id);

        //    return Results.Ok(result);






        //}).WithName("GetElementsCatalog").WithOpenApi().WithTags("Catalogs");


        app.MapGet("/catalogs/{catalogName}", async (ICatalog catalogUseCase, string catalogName, string? category) =>
        {
            var result = await catalogUseCase.RetrieveCatalog(catalogName, category);
            return Results.Ok(result);
        }).WithName("GetElementsCatalogByName").WithOpenApi().WithTags("Catalogs");

        /*app.MapGet("/subcatalogs/{id}", async (ICatalog catalogUseCase, int id) =>
        {
            var result  = await catalogUseCase.RetriveSubCatalog(id);

            return Results.Ok(result);

        }).WithName("GetElementsSubCatalog").WithOpenApi().WithTags("Catalogs");*/

        app.MapPost("/create_element_catalog", async ([FromServices] ICatalog catalogUseCase, AddCatalogRequest catalog) =>
		{
			var result = await catalogUseCase.CreateCatalog(catalog);
			return Results.Ok(result);
		}).WithName("CreateElementCatalog").WithOpenApi().WithTags("Catalogs");

        /*app.MapPost("/create_element_subcatalog", async (ICatalog catalogUseCase, AddSubCatalogRequest catalog) =>
		{
			var result = await catalogUseCase.CreateSubCatalog(catalog);
			return Results.Ok(result);
		}).WithName("CreateElementSubCatalog").WithOpenApi().WithTags("Catalogs");

        app.MapGet("/retrive_element_catalog/{id}/{category}", async (ICatalog catalogUseCase, int id, int category) =>
        {
            var result  = await catalogUseCase.ReadCatalog(new ReadCatalogRequest { Id = id, Category = category});
            return Results.Ok(result);

        }).WithName("GetElementCatalog").WithOpenApi().WithTags("Catalogs");

        app.MapGet("/retrive_element_subcatalog/{id}/{category}", async (ICatalog catalogUseCase, int id, int category) =>
        {
            var result  = await catalogUseCase.ReadSubCatalog(new ReadSubCatalogRequest { Id = id, Category = category});
            return Results.Ok(result);

        }).WithName("GetElementSubCatalog").WithOpenApi().WithTags("Catalogs");

        app.MapGet("/retrive_element_subcatalog_by_catalog/{id}/{category}/{subcategory}", async (ICatalog catalogUseCase, int id, int category, int subcategory) =>
        {
            var result  = await catalogUseCase.RetriveSubCatalogByCatalog(category, id, subcategory);
            return Results.Ok(result);

        }).WithName("GetElementSubCatalogByCatalog").WithOpenApi().WithTags("Catalogs");*/

        app.MapPut("/update_element_catalog", async ([FromServices] ICatalog catalogUseCase, UpdateCatalogRequest catalog) =>
		{
			var result = await catalogUseCase.UpdateCatalog(catalog);
			return Results.Ok(result);
		}).WithName("UpdateElementCatalog").WithOpenApi().WithTags("Catalogs");

        /*app.MapPut("/update_element_subcatalog", async (ICatalog catalogUseCase, UpdateSubCatalogRequest catalog) =>
		{
			var result = await catalogUseCase.UpdateSubCatalog(catalog);
			return Results.Ok(result);
		}).WithName("UpdateElementSubCatalog").WithOpenApi().WithTags("Catalogs");

        app.MapDelete("/delete_element_catalog/{id}/{category}", async ([FromServices] ICatalog catalogUseCase, int id, int category) =>
		{
			var result = await catalogUseCase.DeleteCatalog(new RemoveCatalogRequest { Id = id, Category = category});
			return Results.Ok(result);
		}).WithName("DeleteElementCatalog").WithOpenApi().WithTags("Employees");*/

        app.MapPut("/delete_element_catalog", async ([FromServices] ICatalog catalogUseCase, RemoveCatalogRequest catalog) =>
		{
			var result = await catalogUseCase.DeleteCatalog(catalog);
			return Results.Ok(result);
		}).WithName("DeleteElementCatalog").WithOpenApi().WithTags("Catalogs");

        /*app.MapDelete("/delete_element_subcatalog/{id}/{category}", async ([FromServices] ICatalog catalogUseCase, int id, int category) =>
		{
			var result = await catalogUseCase.DeleteSubCatalog(new RemoveSubCatalogRequest { Id = id, Category = category});
			return Results.Ok(result);
		}).WithName("DeleteElementSubCatalog").WithOpenApi().WithTags("Employees");*/
    }
}
