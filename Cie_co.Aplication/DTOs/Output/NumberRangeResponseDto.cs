using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class NumberRangeResponseDto
    {
        public string ResolutionNumber { get; set; }
        public string ResolutionDate { get; set; }
        public string Prefix { get; set; }
        public long FromNumber { get; set; }
        public long ToNumber { get; set; }
        public string ValidDateFrom { get; set; }
        public string ValidDateTo { get; set; }
        public string TechnicalKey { get; set; }
    }
}
