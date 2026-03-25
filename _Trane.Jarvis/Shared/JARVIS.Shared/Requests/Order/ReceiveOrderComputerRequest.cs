using JARVIS.Shared.DTOs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// ReceiveOrderComputerRequest
    /// </summary>
    public class ReceiveOrderComputerRequest 
    {
        /// <summary>
        /// Computers
        /// </summary>
        public List<ComputerDTO> Computers { get; set; }

        public string UserSession { get; set; }


    }
}
