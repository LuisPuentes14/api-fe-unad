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
    public class InvoiceProductDTO
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("brand")]
        public string Brand { get; set; } = string.Empty;

        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("type_measure_code")]
        public string TypeMeasureCode { get; set; }

        [JsonPropertyName("unit_price")]
        public decimal UnitPrice { get; set; }

        [JsonPropertyName("actua_unit_price")]
        public decimal ActualUnitPrice { get; set; }

        [JsonPropertyName("type_code_actual_price_code")]
        public string TypeCodeActualPriceCode { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("total_price")]
        public decimal TotalPrice { get; set; }

        [JsonPropertyName("annotation")]
        public string Annotation { get; set; } = string.Empty;

        [JsonPropertyName("nit_mandante")]
        public string NitMandante { get; set; } = string.Empty;

        [JsonPropertyName("taxes")]
        public List<InvoiceTaxDTO> Taxes { get; set; } = new List<InvoiceTaxDTO>();

        [JsonPropertyName("charges")]
        public List<InvoiceChargeDTO> Charges { get; set; } = new List<InvoiceChargeDTO>();

        [JsonPropertyName("discounts")]
        public List<InvoiceDiscountDTO> Discounts { get; set; } = new List<InvoiceDiscountDTO>();



        [JsonIgnore]
        [ValidateNever]
        public TypeMeasure TypeMeasure { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public TypeCodeActualPrice TypeCodeActualPrice { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public TypeProductCode TypeProductCode { get; set; }


    }
}
