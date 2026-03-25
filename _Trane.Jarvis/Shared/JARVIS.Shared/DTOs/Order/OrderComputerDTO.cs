using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    /// <summary>
    /// OrderComputerDTO
    /// </summary>
    public class OrderComputerDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }   // Fecha de la orden
        public string Request { get; set; } = string.Empty;  // Solicitud
        public int Quantity { get; set; }   // Cantidad de equipos
        public string PcTypeName { get; set; }
        public decimal UnitCost { get; set; }  // Costo unitario
        public decimal TotalCost { get; set; }  // Costo total
        public string ReplacedAssetTag { get; set; }  // Adjuntos de reemplazo
        public DateTime Eta { get; set; }  // Fecha estimada de entrega
        public string Comments { get; set; } = string.Empty;  // Comentarios
        public string Po { get; set; }  // Orden de compra (opcional)
        public List<RitmDto> Ritm { get; set; }

        public string Status { get; set; }  // Estado de la orden (activo/inactivo)

    }
}
