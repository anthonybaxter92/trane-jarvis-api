using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// CreateComputerOrderRequest
    /// </summary>
    public class SaveOrderComputerRequest : OrderComputerDTO
    {
        public string UserSession { get; set; }

    }


   

}
