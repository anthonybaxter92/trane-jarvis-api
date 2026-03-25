namespace JARVIS.Shared.Requests;

public class UpdateSubCatalogRequest
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
	
    public string Description { get; set; } = string.Empty;

    public string Catalog { get; set; } = string.Empty;

    public int Category { get; set; }
}