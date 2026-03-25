using JARVIS.Shared.Enums;

namespace JARVIS.Shared.Requests;

public class AddSubCatalogRequest
{
    public string Name { get; set; } = string.Empty;
	
    public string Description { get; set; } = string.Empty;

    public int Catalog { get; set; }

    public int Category { get; set; }

    public CatalogTypeEnum catalogType { get; set; }
}