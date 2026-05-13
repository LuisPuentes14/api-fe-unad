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
    public class InvoiceChargeDTO
    {
        [JsonPropertyName("type_detailed_charge_code")]
        public string TypeDetailedChargeCode { get; set; }       

        [JsonPropertyName("percentage")]
        public string Percentage { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("charge_base")]
        public decimal ChargeBase { get; set; }




        [JsonIgnore]
        [ValidateNever]
        public TypeDetailedCharge? TypeDetailedCharge { get; set; }

    }
}
