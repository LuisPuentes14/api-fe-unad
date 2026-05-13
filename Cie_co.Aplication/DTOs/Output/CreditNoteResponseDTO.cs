using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class CreditNoteResponseDTO
    {
        [JsonPropertyName("dian_response")]
        public DianResponseDto DianResponse { get; set; }

        [JsonPropertyName("invoice_number")]
        public string InvoiceNumber { get; set; }

        [JsonPropertyName("cufe")]
        public string cufe { get; set; }

        [JsonPropertyName("pdf_base64")]
        public string PdfBase64 { get; set; }
    }
}
