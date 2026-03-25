using JARVIS.Shared.DTOs;

namespace JARVIS.Domain.Entities
{
    /// <summary>
    /// ServiceAccount
    /// </summary>
    public class ServiceAccount : AssetDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string LastPassword { get; set; } = string.Empty;
        public int PlantId { get; set; }
        public int Quantity { get; set; }

    }
}
