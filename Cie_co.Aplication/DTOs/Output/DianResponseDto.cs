using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class DianResponseDto
    {
        [JsonPropertyName("error_message")]
        public List<string> ErrorMessage { get; set; } = new();

        [JsonPropertyName("is_valid")]
        public bool IsValid { get; set; }

        [JsonPropertyName("status_code")]
        public string StatusCode { get; set; }

        [JsonPropertyName("status_description")]
        public string StatusDescription { get; set; }

        [JsonPropertyName("status_message")]
        public string StatusMessage { get; set; }

        [JsonPropertyName("xml_base64_bytes")]
        public byte[] XmlBase64Bytes { get; set; }

        [JsonPropertyName("xml_bytes")]
        public byte[] XmlBytes { get; set; }

        [JsonPropertyName("xml_document_key")]
        public string XmlDocumentKey { get; set; }

        [JsonPropertyName("xml_file_name")]
        public string XmlFileName { get; set; }
    }
}
