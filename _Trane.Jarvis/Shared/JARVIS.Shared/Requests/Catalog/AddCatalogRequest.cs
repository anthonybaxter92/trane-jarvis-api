using JARVIS.Shared.Enums;

namespace JARVIS.Shared.Requests;

public class AddCatalogRequest
{
    public string Name { get; set; } = string.Empty;
	
    public string Description { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Catalog { get; set; } = string.Empty;

}