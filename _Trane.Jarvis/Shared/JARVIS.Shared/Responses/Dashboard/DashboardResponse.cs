using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Responses
{
    public class DashboardResponse
    {
        public ChartDataDTO ComprasTi { get; set; } = new();
        public ChartDataDTO Asignaciones { get; set; } = new();
        public ComputadorasDataDTO Computadoras { get; set; } = new();
    }

    public class ChartDataDTO
    {
        public List<string> Categories { get; set; } = new();
        public List<SeriesDataDTO> Series { get; set; } = new();
    }

    public class SeriesDataDTO
    {
        public string Name { get; set; } = string.Empty;
        public List<int> Data { get; set; } = new();
    }

    public class ComputadorasDataDTO
    {
        public List<string> Categories { get; set; } = new();
        public List<SeriesDataDTO> Series { get; set; } = new();
        public HighlightDataDTO Highlight { get; set; } = new();
    }

    public class HighlightDataDTO
    {
        public string Month { get; set; } = string.Empty;
        public int Value { get; set; }
    }

}
