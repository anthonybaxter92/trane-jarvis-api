using JARVIS.Domain.Entities;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Requests;
using JARVIS.Shared.DTOs;

namespace JARVIS.Application.Ports;

public interface ICatalog
{
	Task<ResponseList<CatalogDTO>> GetCatalogs();

	Task<ResponseList<SubCatalog>> GetSubCatalogs();

	Task<ResponseList<Catalog>> RetriveCatalog(int id);

	Task<ResponseList<Catalog>> RetriveSubCatalog(int id);

	Task<ResponseList<Catalog>> RetriveSubCatalogByCatalog(int catalog, int id, int subcatalog);

	Task<ResponseT<AddCatalogResponse>> CreateCatalog(AddCatalogRequest request);

	Task<ResponseT<AddSubCatalogResponse>> CreateSubCatalog(AddSubCatalogRequest request);

	Task<ResponseT<ReadCatalogResponse>> ReadCatalog(ReadCatalogRequest request);

	Task<ResponseT<ReadSubCatalogResponse>> ReadSubCatalog(ReadSubCatalogRequest request);

	Task<ResponseT<UpdateCatalogResponse>> UpdateCatalog(UpdateCatalogRequest request);

	Task<ResponseT<UpdateSubCatalogResponse>> UpdateSubCatalog(UpdateSubCatalogRequest request);

	Task<ResponseT<RemoveCatalogResponse>> DeleteCatalog(RemoveCatalogRequest request);

	Task<ResponseT<RemoveSubCatalogResponse>> DeleteSubCatalog(RemoveSubCatalogRequest request);
	Task<ResponseList<dynamic>> RetrieveCatalog(string catalogName, string? category);
}