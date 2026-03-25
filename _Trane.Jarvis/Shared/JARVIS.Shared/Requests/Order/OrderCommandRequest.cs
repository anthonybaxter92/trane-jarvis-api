using JARVIS.Shared.DTOs;
using JARVIS.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.Requests
{
    /// <summary>
    /// OrderCommandRequest
    /// </summary>
    public class OrderCommandRequest : OrderDTO
    {
        /// <OrderType>
        /// AssetType
        /// </summary>
        public OrderTypeEnum OrderType { get; set; }

        /// <summary>
        /// CommandType
        /// </summary>
        public CommandTypeEnum CommandType { get; set; }

        /// <summary>
        /// OrderData
        /// </summary>
        public object OrderData { get; set; }

        /// <summary>
        /// UserSession
        /// </summary>
        public string UserSession { get; set; }
    }
}
