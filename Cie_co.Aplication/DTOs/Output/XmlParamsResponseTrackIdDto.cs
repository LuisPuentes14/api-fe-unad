using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class XmlParamsResponseTrackIdDto
    {
        public string DocumentKey { get; set; }
        public string ProcessedMessage { get; set; }
        public string SenderCode { get; set; }
        public bool Success { get; set; }
        public string XmlFileName { get; set; }
    }
}
