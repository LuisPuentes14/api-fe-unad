using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class UploadDocumentResponseDto
    {
        public List<XmlParamsResponseTrackIdDto> ErrorMessageList { get; set; } = new();
        public string ZipKey { get; set; }
    }
}
