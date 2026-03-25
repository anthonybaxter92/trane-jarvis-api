using JARVIS.Application.Ports;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Infrastructure.Logging.Contracts;
using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Responses;

namespace JARVIS.Application.UseCases;

/// <summary>
/// CatalogUseCase
/// </summary>
public class CatalogUseCase(ILoggerService logger, IUnitOfWork unitOfWork) : ICatalog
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
    /// 
    /// </summary>
    /// <returns></returns>
    //   public async Task<ResponseList<Catalog>> GetCatalogs()
    //{
    //	ResponseList<Catalog> response = new();
    //	List<Catalog> catalogs;

    //	try
    //	{
    //           catalogs = await _unitOfWork.CatalogRepository.GetCatalogs();
    //		response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
    //	}
    //	catch (Exception ex)
    //	{
    //		_logger.LogError($"Error al obtener la lista de catálogos: {ex.Message}", ex);
    //		response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
    //	}

    //	return response;
    //}


    public async Task<ResponseList<CatalogDTO>> GetCatalogs()
    {
        ResponseList<CatalogDTO> response = new();

        try
        {
            // Obtener los catalog types desde el repositorio
            var catalogTypes = await _unitOfWork.CatalogRepository.GetCatalogTypes();

            // Crear un diccionario para buscar por descripción en español
            var catalogTypeDict = Enum.GetValues(typeof(CatalogTypeEnum))
                .Cast<CatalogTypeEnum>()
                .ToDictionary(e => e.GetDescription(), e => e.ToString());

            // Mapear los datos con el enum
            var catalogs = catalogTypes.Select(a => new CatalogDTO
            {
                Catalog_Id = a.CatalogTypeId,
                Name = a.CatalogTypeName,
               
                CatalogType = catalogTypeDict.TryGetValue(a.CatalogTypeName, out var enumName) ? enumName : null
            }).ToList();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener la lista de catálogos: {ex.Message}", ex);
            response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
        }

        return response;
    }


    public async Task<ResponseList<SubCatalog>> GetSubCatalogs()
	{
		ResponseList<SubCatalog> response = new();
		List<SubCatalog> catalogs;

		try
		{
            catalogs = await _unitOfWork.CatalogRepository.GetSubCatalogs();
			response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al obtener la lista de catálogos: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
	}

    public async Task<ResponseList<Catalog>> RetriveCatalog(int id)
	{
		ResponseList<Catalog> response = new();
		List<Catalog> catalogs;

		try
		{
            catalogs = await _unitOfWork.CatalogRepository.RetriveCatalog(id);
			response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al obtener el catálogo especificado: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
	}
    //public async Task<ResponseList<Catalog>> RetrieveCatalog(CatalogType catalogType)
    //{
    //    ResponseList<Catalog> response = new();

    //    try
    //    {
    //        var catalogs = await _unitOfWork.CatalogRepository.RetrieveCatalog(catalogType);
    //        response.update(StatusCodes.Status200OK, "OK", catalogs);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError($"Error al obtener el catálogo {catalogType}: {ex.Message}", ex);
    //        response.update(StatusCodes.Status500, $"Error: {ex.Message}", new());
    //    }

    //    return response;
    //}


    //public async Task<ResponseList<dynamic>> RetrieveCatalog(string catalogName)
    //{
    //	ResponseList<dynamic> response = new();

    //	try
    //	{
    //		if (!Enum.TryParse(catalogName, true, out CatalogType catalogType))
    //		{
    //			response.update(StatusCodes.Status400BadRequest, $"El catálogo '{catalogName}' no es válido.", new());
    //			return response;
    //		}

    //		var catalogs = await _unitOfWork.CatalogRepository.RetrieveCatalog(catalogType);
    //		response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
    //	}
    //	catch (Exception ex)
    //	{
    //		_logger.LogError($"Error al obtener el catálogo '{catalogName}': {ex.Message}", ex);
    //		response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
    //	}

    //	return response;
    //}


    public async Task<ResponseList<dynamic>> RetrieveCatalog(string catalogName, string? category = null)
    {
        ResponseList<dynamic> response = new();

        try
        {
            // ✅ Validamos si el catálogo es válido
            if (!Enum.TryParse(catalogName, true, out CatalogTypeEnum catalogType))
            {
                response.update(StatusCodes.Status400BadRequest, $"El catálogo '{catalogName}' no es válido.", new());
                return response;
            }

            // 🔄 Mapeamos la categoría del inglés al español si aplica
            if (!string.IsNullOrEmpty(category))
            {
                if (catalogType == CatalogTypeEnum.Brand && Enum.TryParse<BrandTypeEnum>(category, true, out var brandCategory))
                {
                    category = brandCategory.GetDescription();  // Celulares, Computadoras, etc.
                }
                else if (catalogType == CatalogTypeEnum.Model && Enum.TryParse<ModelTypeEnum>(category, true, out var modelCategory))
                {
                    category = modelCategory.GetDescription();  // Ap, Celulares, etc.
                }
                else
                {
                    response.update(StatusCodes.Status400BadRequest, $"La categoría '{category}' no es válida para el catálogo '{catalogName}'.", new());
                    return response;
                }
            }

            // 📡 Recuperamos los datos del catálogo desde el repositorio
            var catalogs = await _unitOfWork.CatalogRepository.RetrieveCatalog(catalogType, category);
            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error al obtener el catálogo '{catalogName}': {ex.Message}", ex);
            response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
        }

        return response;
    }


    //public async Task<ResponseList<dynamic>> RetrieveCatalog(string catalogName, string? category = null)
    //{
    //    ResponseList<dynamic> response = new();

    //    try
    //    {
    //        if (!Enum.TryParse(catalogName, true, out CatalogTypeEnum catalogType))
    //        {
    //            response.update(StatusCodes.Status400BadRequest, $"El catálogo '{catalogName}' no es válido.", new());
    //            return response;
    //        }

    //        // 🌐 Validación y conversión usando BrandTypeEnum
    //        if (!string.IsNullOrEmpty(category))
    //        {
    //            if (Enum.TryParse<BrandTypeEnum>(category, true, out var brandCategory))
    //            {
    //                category = brandCategory.GetDescription();  // 🔄 Conversión al español
    //            }
    //            else
    //            {
    //                response.update(StatusCodes.Status400BadRequest, $"La categoría '{category}' no es válida.", new());
    //                return response;
    //            }
    //        }

    //        var catalogs = await _unitOfWork.CatalogRepository.RetrieveCatalog(catalogType, category);
    //        response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError($"Error al obtener el catálogo '{catalogName}': {ex.Message}", ex);
    //        response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
    //    }

    //    return response;
    //}




    //    private readonly Dictionary<string, string> _categoryMappings = new()
    //{
    //    { "mobilePhones", "Celulares" },
    //    { "computers", "Computadoras" },
    //    { "printers", "Impresoras" }
    //    // Agrega más categorías aquí si es necesario
    //};

    //public async Task<ResponseList<dynamic>> RetrieveCatalog(string catalogName, string? category = null)
    //{
    //    ResponseList<dynamic> response = new();

    //    try
    //    {
    //        if (!Enum.TryParse(catalogName, true, out CatalogTypeEnum catalogType))
    //        {
    //            response.update(StatusCodes.Status400BadRequest, $"El catálogo '{catalogName}' no es válido.", new());
    //            return response;
    //        }

    //        // 🌐 Mapeo de categoría de inglés a español si existe
    //        if (!string.IsNullOrEmpty(category) && _categoryMappings.TryGetValue(category, out var categoryInSpanish))
    //        {
    //            category = categoryInSpanish;
    //        }

    //        var catalogs = await _unitOfWork.CatalogRepository.RetrieveCatalog(catalogType, category);
    //        response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError($"Error al obtener el catálogo '{catalogName}': {ex.Message}", ex);
    //        response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
    //    }

    //    return response;

    //}

    //public async Task<ResponseList<dynamic>> RetrieveCatalog(string catalogName, string? category = null)
    //{
    //    ResponseList<dynamic> response = new();

    //    try
    //    {
    //        if (!Enum.TryParse(catalogName, true, out CatalogTypeEnum catalogType))
    //        {
    //            response.update(StatusCodes.Status400BadRequest, $"El catálogo '{catalogName}' no es válido.", new());
    //            return response;
    //        }

    //        var catalogs = await _unitOfWork.CatalogRepository.RetrieveCatalog(catalogType, category);
    //        response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError($"Error al obtener el catálogo '{catalogName}': {ex.Message}", ex);
    //        response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
    //    }

    //    return response;
    //}



    public async Task<ResponseList<Catalog>> RetriveSubCatalog(int id)
	{
		ResponseList<Catalog> response = new();
		List<Catalog> catalogs;

		try
		{
            catalogs = await _unitOfWork.CatalogRepository.RetriveSubCatalog(id);
			response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al obtener el catálogo especificado: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
	}

	public async Task<ResponseList<Catalog>> RetriveSubCatalogByCatalog(int catalog, int id, int subcatalog)
	{
		ResponseList<Catalog> response = new();
		List<Catalog> catalogs;

		try
		{
            catalogs = await _unitOfWork.CatalogRepository.RetriveSubCatalogByCatalog(catalog, id, subcatalog);
			response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalogs);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al obtener el catálogo especificado: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
	}
	
    public async Task<ResponseT<AddCatalogResponse>> CreateCatalog(AddCatalogRequest request)
    {
        ResponseT<AddCatalogResponse> response = new();
		AddCatalogResponse catalog;

		try
		{
            if (!Enum.TryParse(request.Catalog, true, out CatalogTypeEnum catalogType))
            {
                response.update(StatusCodes.Status400BadRequest, $"El catálogo '{request.Catalog}' no es válido.", new());
                return response;
            }

            catalog = await _unitOfWork.CatalogRepository.InsertCatalogAsync(request, catalogType);

            await _unitOfWork.Commit();


            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalog);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al insertar el elemento al catálogo: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
    }

	public async Task<ResponseT<AddSubCatalogResponse>> CreateSubCatalog(AddSubCatalogRequest request)
    {
        ResponseT<AddSubCatalogResponse> response = new();
		AddSubCatalogResponse catalog;

		try
		{
            catalog = await _unitOfWork.CatalogRepository.InsertSubCatalogAsync(request);
            await _unitOfWork.Commit();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalog);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al insertar el elemento al catálogo: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
    }

    public async Task<ResponseT<ReadCatalogResponse>> ReadCatalog(ReadCatalogRequest request)
    {
        ResponseT<ReadCatalogResponse> response = new();
		ReadCatalogResponse catalog;

		try
		{
            catalog = await _unitOfWork.CatalogRepository.ReadCatalogAsync(request);
			response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalog);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al obtener el elemento del catálogo: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
    }

	public async Task<ResponseT<ReadSubCatalogResponse>> ReadSubCatalog(ReadSubCatalogRequest request)
    {
        ResponseT<ReadSubCatalogResponse> response = new();
		ReadSubCatalogResponse catalog;

		try
		{
            catalog = await _unitOfWork.CatalogRepository.ReadSubCatalogAsync(request);
			response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalog);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al obtener el elemento del catálogo: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
    }

    public async Task<ResponseT<UpdateCatalogResponse>> UpdateCatalog(UpdateCatalogRequest request)
    {
        ResponseT<UpdateCatalogResponse> response = new();
		UpdateCatalogResponse catalog;

		try
		{
            if (!Enum.TryParse(request.Catalog, true, out CatalogTypeEnum catalogType))
            {
                response.update(StatusCodes.Status400BadRequest, $"El catálogo '{request.Catalog}' no es válido.", new());
                return response;
            }

            catalog = await _unitOfWork.CatalogRepository.UpdateCatalogAsync(request, catalogType);
            await _unitOfWork.Commit();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalog);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al actualizar el elemento del catálogo: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
    }

	public async Task<ResponseT<UpdateSubCatalogResponse>> UpdateSubCatalog(UpdateSubCatalogRequest request)
    {
        ResponseT<UpdateSubCatalogResponse> response = new();
		UpdateSubCatalogResponse catalog;

		try
		{
            catalog = await _unitOfWork.CatalogRepository.UpdateSubCatalogAsync(request);
            await _unitOfWork.Commit();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalog);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al actualizar el elemento del catálogo: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
    }

    public async Task<ResponseT<RemoveCatalogResponse>> DeleteCatalog(RemoveCatalogRequest request)
    {
        ResponseT<RemoveCatalogResponse> response = new();
		RemoveCatalogResponse catalog;

		try
		{
            if (!Enum.TryParse(request.Catalog, true, out CatalogTypeEnum catalogType))
            {
                response.update(StatusCodes.Status400BadRequest, $"El catálogo '{request.Catalog}' no es válido.", new());
                return response;
            }

            catalog = await _unitOfWork.CatalogRepository.SoftDeleteCatalogAsync(request, catalogType);
            await _unitOfWork.Commit();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalog);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al eliminar el elemento del catálogo: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
    }

	public async Task<ResponseT<RemoveSubCatalogResponse>> DeleteSubCatalog(RemoveSubCatalogRequest request)
    {
        ResponseT<RemoveSubCatalogResponse> response = new();
		RemoveSubCatalogResponse catalog;

		try
		{
            catalog = await _unitOfWork.CatalogRepository.SoftDeleteSubCatalogAsync(request);
            await _unitOfWork.Commit();

            response.update(StatusCodes.Status200OK, ReasonPhrases.GetReasonPhrase(StatusCodes.Status200OK), catalog);
		}
		catch (Exception ex)
		{
			_logger.LogError($"Error al eliminar el elemento del catálogo: {ex.Message}", ex);
			response.update(StatusCodes.Status500, ReasonPhrases.GetReasonPhrase(StatusCodes.Status500) + ex.Message, new());
		}

		return response;
    }
}