using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Shared.DTOs
{
    public class InventoryListDTO
    {

        /// <summary>
        /// ItemType: Representa al enum DeviceType o NetworkType: Vlans, Celulares, Computadoras, etc. se envia su valor y funciona para hacer swtich de pantalla.
        /// </summary>
        public int ItemType { get; set; }

        /// <summary>
        /// ItemName: Celulares, Computadoras, etc. es el nombre a utilizar como título de pantalla y funciona para hacer swtich de pantalla.
        /// </summary>
        public string ItemName { get; set; }
    }
}
