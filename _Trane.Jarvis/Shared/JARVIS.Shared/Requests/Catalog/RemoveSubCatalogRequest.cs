namespace JARVIS.Shared.Requests;

public class RemoveSubCatalogRequest
{
    public int Id { get; set; }

    public int Catalog { get; set; }
    
    public int Category { get; set; }
}