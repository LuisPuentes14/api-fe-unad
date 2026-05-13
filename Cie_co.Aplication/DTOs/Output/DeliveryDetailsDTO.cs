using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class DeliveryDetailsDTO
    {
        public DateTime Date { get; set; }
        public PhysicalAddressDTO Address { get; set; }

        /// <summary>
        /// Información sobre la empresa de transporte.
        /// </summary>
        public ConveyorDTO Conveyor { get; set; }
    }
}
