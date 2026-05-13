using Cie_co.Aplication.DTOs.Output;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Input
{
    public class InvoiceDTO
    {
        [JsonPropertyName("date")]
        public DateTime Date { get; set; } = DateTime.UtcNow.AddHours(-5);

        [JsonPropertyName("expiration_date")]
        public DateTime ExpirationDate { get; set; } = DateTime.UtcNow.AddHours(-5).AddMonths(1);

        [JsonPropertyName("type_currency")]
        public string TypeCurrency { get; set; }

        [JsonPropertyName("business")]
        public InvoiceBusinessDTO Business { get; set; }

        [JsonPropertyName("customer")]
        public InvoiceCustomerDTO Customer { get; set; }

        [JsonPropertyName("products")]
        public List<InvoiceProductDTO> Products { get; set; }

        [JsonPropertyName("payment_details")]
        public InvoicePaymentDetailsDTO PaymentDetails { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public string Cufe { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public string InvoiceNumber { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public string QRBase64 { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public TotalsDTO Totals { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public string UUIDSecurityAlgorithm { get; set; }


    }
}
