using Cie_co.Domain.EntitiesDataBase;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Input
{
    public class InvoiceNumberRangeDTO
    {
        [JsonPropertyName("technical_key")]
        public string TechnicalKey { get; set; }

        [JsonPropertyName("resolution_number")]
        public string ResolutionNumber { get; set; }

        [JsonPropertyName("resolution_date")]
        public string ResolutionDate { get; set; }

        [JsonPropertyName("start_date")]
        public string StartDate { get; set; }

        [JsonPropertyName("end_date")]
        public string EndDate { get; set; }

        [JsonPropertyName("prefix")]
        public string Prefix { get; set; }

        [JsonPropertyName("start_number")]
        public string StartNumber { get; set; }

        [JsonPropertyName("end_number")]
        public string EndNumber { get; set; }

        [JsonPropertyName("current_number")]
        public string CurrentNumber { get; set; }

        [JsonPropertyName("type_document_code")]
        public string TypeDocumentCode { get; set; }




        [JsonIgnore]
        [ValidateNever]
        public TypeDocument TypeDocument { get; set; }
    }
}
