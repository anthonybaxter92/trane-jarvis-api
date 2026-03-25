namespace JARVIS.Shared.Responses;

public class ReadSubCatalogResponse
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
	
    public string Description { get; set; } = string.Empty;

    public int Catalog { get; set; }
    
    public int Category { get; set; }
}
