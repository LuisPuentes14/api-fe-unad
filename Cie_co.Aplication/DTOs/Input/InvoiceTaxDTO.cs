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
    public class InvoiceTaxDTO
    {
        [JsonPropertyName("type_tax_code")]
        public string TypeTaxCode { get; set; }       

        [JsonPropertyName("percentage")]
        public string Percentage { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("tax_base")]
        public decimal TaxBase { get; set; }

        [JsonPropertyName("per_unit")]
        public int PerUnit { get; set; }
        public bool IsTaxWithholding { get; set; } = false;




        [JsonIgnore]
        [ValidateNever]
        public TypeTax? TypeTax { get; set; }

    }
}
