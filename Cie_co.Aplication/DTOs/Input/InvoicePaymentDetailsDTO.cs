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
    public class InvoicePaymentDetailsDTO
    {
        [JsonPropertyName("form_code")]
        public string FormCode { get; set; }

        [JsonPropertyName("method_code")]
        public string MethodCode { get; set; }




        [JsonIgnore]
        [ValidateNever]
        public TypeFormPayment TypePaymentForm { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public TypePaymentMethod TypePaymentMethod { get; set; }
    }
}
