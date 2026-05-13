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
    public class InvoiceDiscountDTO
    {
        [JsonPropertyName("type_discount_code")]
        public string TypeDiscountCode { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("percentage")]
        public string Percentage { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("discount_base")]
        public decimal DiscountBase { get; set; }




        [JsonIgnore]
        [ValidateNever]
        public TypeDiscount? TypeDiscount { get; set; }
    }
}
