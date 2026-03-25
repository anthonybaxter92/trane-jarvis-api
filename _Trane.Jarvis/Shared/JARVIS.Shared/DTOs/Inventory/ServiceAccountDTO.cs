namespace JARVIS.Shared.DTOs;

public class ServiceAccountDTO : AssetDTO
{
    public string Title { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string LastPassword { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public int Quantity { get; set; }
}
