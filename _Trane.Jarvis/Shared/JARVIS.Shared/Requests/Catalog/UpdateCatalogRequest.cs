namespace JARVIS.Shared.Requests;

public class UpdateCatalogRequest
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
	
    public string Description { get; set; } = string.Empty;

    public string Catalog { get; set; } = string.Empty;
}