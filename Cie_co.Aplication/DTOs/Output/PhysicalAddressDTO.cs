using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class PhysicalAddressDTO
    {
        public State State { get; set; }
        public City City { get; set; }
        public string Line { get; set; }
        public Country Country { get; set; }
    }
}
