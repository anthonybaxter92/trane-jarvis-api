namespace JARVIS.Shared.DTOs;

//public class OrderAccessoryDTO
//{
//    public string Id { get; set; }
//    public string Usuario_Alta { get; set; }
//    public string Solicitante_TI { get; set; } = string.Empty;
//    public string Usuario_Solicitante { get; set; } = string.Empty;
//    public string Fecha_De_Solicitud { get; set; }
//    public string RITM { get; set; }
//    public string Request_Coupa { get; set; }
//    public string Cantidad { get; set; } = string.Empty;
//    public string Costo { get; set; } = string.Empty;
//    public string Total { get; set; } = string.Empty;
//    public string Comentarios { get; set; } = string.Empty;
//    public string CPO { get; set; } = string.Empty;
//    public string Proveedor { get; set; } = string.Empty;
//    public string Tipo_Articulo { get; set; }
//}
public class OrderAccessoryDTO
{
    public int OrderId { get; set; }
    public string Applicant { get; set; } = string.Empty;
    public string ApplicantUser { get; set; } = string.Empty;
    public DateTime DateRequested { get; set; }
    public string Ritm { get; set; } = string.Empty;
    public string RequestCoupa { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string ArticleName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string Cpo { get; set; } = string.Empty;
}
public class OrderAccessoryData
{
    public int OrderId { get; set; }
}
