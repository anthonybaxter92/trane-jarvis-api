using System.ComponentModel.DataAnnotations;

namespace JARVIS.Domain.Entities;

public class SubCatalog
{
	public int Subcatalog_Id { get; set; }
    
    [Required(ErrorMessage = "Nombre es requerido")]
    [StringLength(100, ErrorMessage = "Nombre no puede ser mayor a 100 caracteres")]
    public required string Name { get; set; }
	
    public string? Description { get; set; }

    public int Catalog_Id { get; set; }
}
