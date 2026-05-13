using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class EventResponseDto
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string ValidationDate { get; set; }
        public string XmlBytesBase64 { get; set; }
    }
}
