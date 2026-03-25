namespace JARVIS.Shared.Responses;

public class ReadCatalogResponse
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
	
    public string Description { get; set; } = string.Empty;

    public int Category { get; set; }
    public int Catalog { get; set; }
}
