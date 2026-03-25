using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    public class AssetTypeDTO
    {
        public int AssetTypeId { get; set; }
        public string AssetTypeName { get; set; } = string.Empty;
    }
    public class CatalogTypeDTO
    {
        public int CatalogTypeId { get; set; }
        public string CatalogTypeName { get; set; } = string.Empty;
    }

    public class CatalogDTO
    {
        public int Catalog_Id { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public string CatalogType { get; set; }
    }

}
