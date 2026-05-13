using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Input
{
    public class InvoiceCertificateDTO
    {
        [JsonPropertyName("file_base64")]
        public string FileBase64 { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
}
