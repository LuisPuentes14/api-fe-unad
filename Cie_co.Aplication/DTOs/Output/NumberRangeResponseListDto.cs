using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class NumberRangeResponseListDto
    {
        public string OperationCode { get; set; }
        public string OperationDescription { get; set; }
        public List<NumberRangeResponseDto> ResponseList { get; set; }
    }
}
