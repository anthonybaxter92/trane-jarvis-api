using JARVIS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAT.Management.Application.Ports
{
    /// <summary>
    /// IGenerateAxenReport
    /// </summary>
    public interface IGenerateAxenReport
    {
        Task<List<Employee>> GenerateAxenReport(string parameter);
    }
}
