using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class GetCreditNoteResponseDTO
    {
        [JsonPropertyName("pdf_base64")]
        public string? PdfBase64 { get; set; } = "";

        [JsonPropertyName("xml_base64")]
        public string? XmlBase64 { get; set; } = "";
    }
}
