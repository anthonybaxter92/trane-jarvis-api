using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports.Repositories;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;
using JARVIS.Infrastructure.MSSQL;
using Dapper;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using JARVIS.Shared.Enums;

namespace JARVIS.Infrastructure.Repositories
{
    
    public class CatalogRepository : ICatalogRepository
    {
        /// <summary>
        /// DataContext
        /// </summary>
        private readonly DataContext _dataContext;

        /// <summary>
        /// CatalogRepository
        /// </summary>
        /// <param name="_context"></param>
        public CatalogRepository(DataContext _context) { _dataContext = _context; }

        private readonly List<string> catalogs = ["Aliases", "Áreas", "Capacidades", "Carriers", "Estaciones", "Itsps", "Marcas", "Métodos de Adquisición", "Ous", "Planes", "Plantas", "Proveedores", "Tipos de Articulo", "Tipos de PC"];
        
        public async Task<List<Catalog>> GetCatalogs()
        {
            List<Catalog> list_catalogs = new List<Catalog>();

            foreach (var nc in this.catalogs)
            {
                list_catalogs.Add(
                    new Catalog
                    {
                        Catalog_Id = catalogs.IndexOf(nc) + 1,
						Name = nc,
						Description = " "
                    }
                );
            }

            return list_catalogs;
        }

        public async Task<List<CatalogTypeDTO>> GetCatalogTypes()
        {
            var catalogTypes = await _dataContext.QueryAsync<CatalogTypeDTO>(
                "SELECT CatalogTypeId, CatalogTypeName FROM CatalogType",
                commandType: CommandType.Text
            );

            return catalogTypes.ToList();

        }
        private readonly List<string> subcatalogs = ["Models"];

        public async Task<List<SubCatalog>> GetSubCatalogs()
        {
            List<SubCatalog> list_subcatalogs = new List<SubCatalog>();

            foreach (var nsc in subcatalogs)
            {
                list_subcatalogs.Add(
                    new SubCatalog
                    {
                        Subcatalog_Id = subcatalogs.IndexOf(nsc) + 1,
                        Name = nsc,
                        Description = " ",
                        Catalog_Id = 0
                    }
                );
            }

            return list_subcatalogs;
        }

        public async Task<List<Catalog>> RetriveCatalog(int id_catalog)
        {
            var query = "SELECT " + this.GetCatalogIdName(id_catalog) + " AS CatalogId, Name, Description FROM " + this.GetCatalogTableName(id_catalog) + " WHERE DeletedAt IS NULL";
            var catalogs_list = await _dataContext.QueryAsync<Catalog>(query, commandType: CommandType.Text);

            return catalogs_list.AsList();
        }

        public async Task<List<Catalog>> RetriveSubCatalog(int id_subcatalog)
        {
            var query = "SELECT " + this.GetSubCatalogIdName(id_subcatalog) + " AS SubcatalogId, Name, Description FROM " + this.GetSubCatalogTableName(id_subcatalog) + " WHERE DeletedAt IS NULL";
            var subcatalog_list = await _dataContext.QueryAsync<Catalog>(query, commandType: CommandType.Text);

            return subcatalog_list.AsList();
        }

        public async Task<List<Catalog>> RetriveSubCatalogByCatalog(int catalog, int id_catalog, int subcatalog)
        {
            var query = "SELECT " + this.GetSubCatalogIdName(subcatalog) + " AS SubcatalogId, Name, Description FROM " + this.GetSubCatalogTableName(subcatalog) + " WHERE DeletedAt IS NULL AND " + GetSubCatalogIdName(catalog) + " = " + id_catalog;
            var subcatalog_list = await _dataContext.QueryAsync<Catalog>(query, commandType: CommandType.Text);

            return subcatalog_list.AsList();
        }

        public async Task<AddCatalogResponse> InsertCatalogAsync(AddCatalogRequest values, CatalogTypeEnum catalog)
        {
            _catalogAttributesMappings.TryGetValue(catalog, out var mapping);

            //var subcatalogs = await _dataContext.ExecuteAsync("INSERT INTO " + this.GetSubCatalogTableName(subcatalog.Category) + $" ({mapping.IdColumn} , Description) VALUES (@Name, @Description, @Catalog)", subcatalog, commandType: CommandType.Text);
            await _dataContext.ExecuteAsync($"INSERT INTO {mapping.TableName}({mapping.colums}) VALUES({mapping.values})", values, commandType: CommandType.Text);

            return new AddCatalogResponse();
        }

        public async Task<AddSubCatalogResponse> InsertSubCatalogAsync(AddSubCatalogRequest subcatalog)
        {
            if (!_catalogMappings.TryGetValue(subcatalog.catalogType, out var mapping))
                throw new ArgumentException($"El catálogo '{subcatalog.catalogType}' no es válido.");


            var subcatalogs = await _dataContext.ExecuteAsync("INSERT INTO " + this.GetSubCatalogTableName(subcatalog.Category) + $" ({mapping.IdColumn} , Description) VALUES (@Name, @Description, @Catalog)", subcatalog, commandType: CommandType.Text);

            return new AddSubCatalogResponse();
        }

        public async Task<ReadCatalogResponse> ReadCatalogAsync(ReadCatalogRequest catalog)
        {
            var specified_catalog = await _dataContext.QueryAsync<Catalog>("SELECT " + this.GetCatalogIdName(catalog.Id) + " AS CatalogId, Name, Description FROM " + this.GetCatalogTableName(catalog.Category) +  " WHERE DeletedAt IS NULL AND " + this.GetCatalogIdName(catalog.Id) + " = " + catalog.Id, new { catalog.Id }, commandType: CommandType.Text);

            return new ReadCatalogResponse()
            {
                Id = specified_catalog.SingleOrDefault()!.Catalog_Id,
                Name = specified_catalog.SingleOrDefault()!.Name,
                Description = specified_catalog.SingleOrDefault()!.Description!,
                Category = catalog.Category
            };
        }

        public async Task<ReadSubCatalogResponse> ReadSubCatalogAsync(ReadSubCatalogRequest subcatalog)
        {
            //var specified_subcatalog = await _dataContext.QueryAsync<SubCatalog>("SELECT " + this.GetSubCatalogIdName(subcatalog.Id) + " AS Subcatalog_Id, Name, Description, " + this.GetCatalogIdName(subcatalog.Catalog) + " AS Catalog_Id FROM " + this.GetSubCatalogTableName(subcatalog.Category) +  " WHERE Deleted_At IS NULL AND " + this.GetSubCatalogIdName(subcatalog.Id) + " = " + subcatalog.Id, new { subcatalog.Id }, commandType: CommandType.Text);
            var specified_subcatalog = await _dataContext.QueryAsync<SubCatalog>("SELECT " + this.GetSubCatalogIdName(subcatalog.Id) + " AS SubcatalogId, Name, Description FROM " + this.GetSubCatalogTableName(subcatalog.Category) +  " WHERE DeletedAt IS NULL AND " + this.GetSubCatalogIdName(subcatalog.Id) + " = " + subcatalog.Id, new { subcatalog.Id }, commandType: CommandType.Text);

            return new ReadSubCatalogResponse()
            {
                Id = specified_subcatalog.SingleOrDefault().Subcatalog_Id,
                Name = specified_subcatalog.SingleOrDefault().Name,
                Description = specified_subcatalog.SingleOrDefault().Description,
                Catalog = specified_subcatalog.SingleOrDefault().Catalog_Id,
                Category = subcatalog.Category
            };
        }

        public async Task<UpdateCatalogResponse> UpdateCatalogAsync(UpdateCatalogRequest values, CatalogTypeEnum catalog)
        {
            _updateCatalogAttributesMappings.TryGetValue(catalog, out var mapping);
            
            //var specified_catalog = await _dataContext.ExecuteAsync("UPDATE " + this.GetCatalogTableName(catalog.Category) + " SET Name = '" + catalog.Name + "', Description = '" + catalog.Description + "', UpdatedAt = GETDATE() WHERE " + this.GetCatalogIdName(catalog.Id) + " = " + catalog.Id, commandType: CommandType.Text);
            await _dataContext.ExecuteAsync($"UPDATE {mapping.TableName} SET {mapping.name} = '{values.Name}', {mapping.description} = '{values.Description}', UpdatedAt = GETDATE() WHERE {mapping.id} = {values.Id}", commandType: CommandType.Text);

            return new UpdateCatalogResponse();
        }

        public async Task<UpdateSubCatalogResponse> UpdateSubCatalogAsync(UpdateSubCatalogRequest subcatalog)
        {
            var specified_subcatalog = await _dataContext.ExecuteAsync("UPDATE " + this.GetSubCatalogTableName(subcatalog.Category) + " SET Name = '" + subcatalog.Name + "', Description = '" + subcatalog.Description + "', UpdatedAt = GETDATE() WHERE " + this.GetSubCatalogIdName(subcatalog.Id) + " = " + subcatalog.Id, commandType: CommandType.Text);

            return new UpdateSubCatalogResponse();
        }

        public async Task<RemoveCatalogResponse> SoftDeleteCatalogAsync(RemoveCatalogRequest values, CatalogTypeEnum catalog)
        {
            _updateCatalogAttributesMappings.TryGetValue(catalog, out var mapping);

            //var specified_subcatalog = await _dataContext.ExecuteAsync("UPDATE " + this.GetCatalogTableName(catalog.Category) + " SET DeletedAt = GETDATE() WHERE " + this.GetCatalogIdName(catalog.Id) + " = " + catalog.Id, commandType: CommandType.Text);
            await _dataContext.ExecuteAsync($"UPDATE {mapping.TableName} SET DeletedAt = GETDATE() WHERE {mapping.id} = {values.Id}", commandType: CommandType.Text);

            return new RemoveCatalogResponse();
        }

        public async Task<RemoveSubCatalogResponse> SoftDeleteSubCatalogAsync(RemoveSubCatalogRequest subcatalog)
        {
            var specified_subcatalog = await _dataContext.ExecuteAsync("UPDATE " + this.GetSubCatalogTableName(subcatalog.Category) + " SET DeletedAt = GETDATE() WHERE " + this.GetSubCatalogIdName(subcatalog.Id) + " = " + subcatalog.Id, commandType: CommandType.Text);

            return new RemoveSubCatalogResponse();
        }

        private readonly List<string> names_catalogs = ["Area", "MobileCapacity", "Carrier", "Itsp", "Brand", "AdquisitionMethod", "Ou", "Plans", "Provider", "Article", "PcType"];
        
        private string GetCatalogTableName(int id_catalog)
        {
            return names_catalogs[id_catalog-1];
        }

        private readonly List<string> names_subcatalogs = ["Models"];

        private string GetSubCatalogTableName(int id_subcatalog)
        {
            return names_subcatalogs[id_subcatalog-1];
        }

        private readonly List<string> id_catalogs = ["Areaid", "MobileCapacityId", "CarrierId", "ItspId", "BrandId", "AdquisitionMethodId", "OuId", "PlanId", "ProviderId", "ArticleId", "PcTypeId"];

        private string GetCatalogIdName(int id_catalog)
        {
            return id_catalogs[id_catalog-1];
        }

        private readonly List<string> id_subcatalogs = ["ModelId"];

        private string GetSubCatalogIdName(int id_subcatalog)
        {
            return id_subcatalogs[id_subcatalog-1];
        }



        //        private readonly Dictionary<CatalogType, (string TableName, string IdColumn, string NameColumn)> _catalogMappings = new()
        //{
        //    { CatalogType.Aliases, ("Aliases", "AliasId", "AliasName") },
        //    { CatalogType.Areas, ("Areas", "Area_Id", "AreaName") },
        //    { CatalogType.Capacities, ("Capacities", "CapacityId", "CapacityName") },
        //    { CatalogType.Carriers, ("Carriers", "CarrierId", "CarrierName") },
        //    { CatalogType.Stations, ("Stations", "StationId", "StationName") },
        //    { CatalogType.Itsps, ("Itsps", "ItspId", "ItspName") },
        //    { CatalogType.Brand, ("Brand", "BrandId", "BrandName") },
        //    { CatalogType.AdquisitionMethods, ("Adquisition_Methods", "AdquisitionMethodId", "AdquisitionMethodName") },
        //    { CatalogType.Ous, ("Ous", "OuId", "OuName") },
        //    { CatalogType.Plans, ("Plans", "PlanId", "PlanName") },
        //    { CatalogType.Providers, ("Providers", "ProviderId", "ProviderName") },
        //    { CatalogType.Article, ("Article", "ArticleId", "ArticleName") },
        //    { CatalogType.PcTypes, ("Pc_Types", "PcTypeId", "PcTypeName") }
        //};

        private readonly Dictionary<CatalogTypeEnum, (string TableName, string id, string name, string description)> _updateCatalogAttributesMappings = new()
        {
            { CatalogTypeEnum.Brand, ("Brand", "BrandId", "BrandName" , "Description") },
            { CatalogTypeEnum.Model, ("Model", "ModelId", "ModelName", "Description") },
            { CatalogTypeEnum.Plant, ("Plant", "PlantId", "PlantName", "Description") },
            { CatalogTypeEnum.Area, ("Area", "AreaId", "AreaName", "Description") },
            { CatalogTypeEnum.MobileCapacity, ("MobileCapacity", "MobileCapacityId", "MobileCapacityName", "Description") },
            { CatalogTypeEnum.Carrier, ("Carrier", "Carrier_Id", "Name", "Description") },
            { CatalogTypeEnum.Itsp, ("Itsp", "ItspId", "ItspName", "Description") },
            { CatalogTypeEnum.AdquisitionMethod, ("AdquisitionMethod", "AdquisitionMethodId", "Name", "Description") },
            { CatalogTypeEnum.Ou, ("Ou", "OuId", "OuName", "Description") },
            { CatalogTypeEnum.MobilePlan, ("MobilePlan", "MobilePlanId", "MobilePlanName", "Description") },
            { CatalogTypeEnum.Provider, ("Provider", "ProviderId", "ProviderName", "Description") },
            { CatalogTypeEnum.PcType, ("PcType", "PcTypeId", "PcTypeName", "PcTypeDescription") }
        };

        private readonly Dictionary<CatalogTypeEnum, (string TableName, string colums, string values)> _catalogAttributesMappings = new()
        {
            { CatalogTypeEnum.Brand, ("Brand","BrandName , Description, CategoryName", "@Name, @Description, @Category") },
            { CatalogTypeEnum.Model, ("Model", "ModelName, Description, CategoryName", "@Name, @Description, @Category") },
            { CatalogTypeEnum.Plant, ("Plant", "PlantName, Description", "@Name, @Description") },
            { CatalogTypeEnum.Area, ("Area", "AreaName, Description", "@Name, @Description") },
            { CatalogTypeEnum.MobileCapacity, ("MobileCapacity", "MobileCapacityName, Description", "@Name, @Description") },
            { CatalogTypeEnum.Carrier, ("Carrier", "Name, Description", "@Name, @Description") },
            { CatalogTypeEnum.Itsp, ("Itsp", "ItspName, Description", "@Name, @Description") },
            { CatalogTypeEnum.AdquisitionMethod, ("AdquisitionMethod", "Name, Description", "@Name, @Description") },
            { CatalogTypeEnum.Ou, ("Ou", "OuName, Description", "@Name, @Description") },
            { CatalogTypeEnum.MobilePlan, ("MobilePlan", "MobilePlanName, Description", "@Name, @Description") },
            { CatalogTypeEnum.Provider, ("Provider", "ProviderName, Description", "@Name, @Description") },
            //{ CatalogTypeEnum.ArticleType, ("ArticleType", "ArticleTypeName, Description", "@Name, @Description") },
            { CatalogTypeEnum.PcType, ("PcType", "PcTypeName, PcTypeDescription", "@Name, @Description") }
        };

        private readonly Dictionary<CatalogTypeEnum, (string TableName, string IdColumn, string NameColumn, string ThirdColumn, string CategoryColumn)> _catalogMappings = new()
        {
            { CatalogTypeEnum.Brand, ("Brand", "BrandId as id", "BrandName as name", "description", "CategoryName") },  // Agregamos la columna Category
            { CatalogTypeEnum.Model, ("Model", "ModelId as id", "ModelName as name", "description", "CategoryName") },  // Agregamos la columna Category
            { CatalogTypeEnum.Plant, ("Plant", "PlantId as id", "PlantName as name",  "description", null) },
            { CatalogTypeEnum.Employee, ("Employee", "EmployeeId as id", "(EmployeeName + Surname) as name", "username", null) },
            { CatalogTypeEnum.Area, ("Area", "AreaId as id", "AreaName as name",  "description", null) },
            { CatalogTypeEnum.MobileCapacity, ("MobileCapacity", "MobileCapacityId as id", "MobileCapacityName as name", "description", null) },
            { CatalogTypeEnum.Carrier, ("Carrier", "CarrierId as id", "CarrierName as name", "description", null) },
            { CatalogTypeEnum.Itsp, ("Itsp", "ItspId as id", "ItspName as name", "description", null) },
            { CatalogTypeEnum.AdquisitionMethod, ("AdquisitionMethod", "AdquisitionMethodId as id", "AdquisitionMethodName as name", "description", null) },
            { CatalogTypeEnum.Ou, ("Ou", "OuId as id", "OuName as name", "description", null) },
            { CatalogTypeEnum.MobilePlan, ("MobilePlan", "MobilePlanId as id", "MobilePlanName as name",  "description",null) },
            { CatalogTypeEnum.Provider, ("Provider", "ProviderId as id", "ProviderName as name", "description", null) },
            { CatalogTypeEnum.PcType, ("PcType", "PcTypeId as id", "PcTypeName as name",  "description",null) },

            { CatalogTypeEnum.AssetStatus, ("AssetStatus", "AssetStatusId as id", "AssetStatusName as name",  null,null) },

            { CatalogTypeEnum.Article, ("Article", "ArticleId as id", "ArticleName as name", "description", null) },
        };



        public async Task<List<dynamic>> RetrieveCatalog(CatalogTypeEnum catalogType, string category = null)
        {
            if (!_catalogMappings.TryGetValue(catalogType, out var mapping))
                throw new ArgumentException($"El catálogo '{catalogType}' no es válido.");

        //    var query = $@"
        //SELECT 
        //    {mapping.IdColumn}, 
        //    {mapping.NameColumn}, 
        //    {  mapping.ThirdColumn== null ?   "" : mapping.ThirdColumn } 
        //FROM {mapping.TableName} ";

            var query = $@"
    SELECT 
        {mapping.IdColumn}, 
        {mapping.NameColumn}, 
        {(mapping.ThirdColumn == null ? "'' description" : mapping.ThirdColumn)} 
    FROM {mapping.TableName} WHERE  deletedAt is null" ;

            // Si la categoría es válida y aplica (solo para Brands y Models)
            if (!string.IsNullOrEmpty(category) && (catalogType == CatalogTypeEnum.Brand || catalogType == CatalogTypeEnum.Model))
            {
                query += $" and  {mapping.CategoryColumn} = @Category";
            }

            var parameters = new { Category = category };
            var catalogsList = await _dataContext.QueryAsync<dynamic>(query, parameters, commandType: CommandType.Text);

            return catalogsList.AsList();
        }



    }
}