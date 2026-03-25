using JARVIS.Domain.Entities;
using JARVIS.Shared.Responses;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Enums;
using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Ports.Repositories;

public interface ICatalogRepository
{
    Task<List<CatalogTypeDTO>> GetCatalogTypes();

    Task<List<Catalog>> GetCatalogs();

    Task<List<SubCatalog>> GetSubCatalogs();

    Task<List<Catalog>> RetriveCatalog(int id_catalog);

    Task<List<Catalog>> RetriveSubCatalog(int id_subcatalog);

    Task<List<Catalog>> RetriveSubCatalogByCatalog(int catalog, int id_catalog, int subcatalog);

    Task<AddCatalogResponse> InsertCatalogAsync(AddCatalogRequest catalog, CatalogTypeEnum Type);

    Task<AddSubCatalogResponse> InsertSubCatalogAsync(AddSubCatalogRequest subcatalog);

    Task<ReadCatalogResponse> ReadCatalogAsync(ReadCatalogRequest catalog);

    Task<ReadSubCatalogResponse> ReadSubCatalogAsync(ReadSubCatalogRequest subcatalog);

    Task<UpdateCatalogResponse> UpdateCatalogAsync(UpdateCatalogRequest catalog, CatalogTypeEnum Type);

    Task<UpdateSubCatalogResponse> UpdateSubCatalogAsync(UpdateSubCatalogRequest subcatalog);

    Task<RemoveCatalogResponse> SoftDeleteCatalogAsync(RemoveCatalogRequest catalog, CatalogTypeEnum Type);

    Task<RemoveSubCatalogResponse> SoftDeleteSubCatalogAsync(RemoveSubCatalogRequest subcatalog);

    Task<List<dynamic>> RetrieveCatalog(CatalogTypeEnum catalogType, string category);
}