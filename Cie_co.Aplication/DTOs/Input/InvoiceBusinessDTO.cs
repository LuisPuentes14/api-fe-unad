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
    public class InvoiceBusinessDTO
    {

        [JsonPropertyName("type_environment_code")]
        public string TypeEnvironmentCode { get; set; }       

        [JsonPropertyName("country_code")]
        public string CountryCode { get; set; }        

        [JsonPropertyName("state_code")]
        public string StateCode { get; set; }        

        [JsonPropertyName("city_code")]
        public string CityCode { get; set; }        

        [JsonPropertyName("type_identification_code")]
        public string TypeIdentificationCode { get; set; }     

        [JsonPropertyName("tax_id")]
        public string TaxId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("type_countributor_code")]
        public string TypeContributorCode { get; set; }

        [JsonPropertyName("type_tax_regime_code")]
        public string TypeTaxRegimeCode { get; set; }

        [JsonPropertyName("type_fiscal_responsibility_code")]
        public string TypeFiscalResponsibilityCode { get; set; }

        [JsonPropertyName("commercial_registration")]
        public string CommercialRegistration { get; set; }

        [JsonPropertyName("pin_software")]
        public string PinSoftware { get; set; }

        [JsonPropertyName("identification_software")]
        public string IdentificationSoftware { get; set; }

        [JsonPropertyName("test_set_indentifier")]
        public string TestSetIdentifier { get; set; }

        [JsonPropertyName("test_set")]
        public bool TestSet { get; set; } = true;

        [JsonPropertyName("number_range")]
        public InvoiceNumberRangeDTO NumberRange { get; set; }

        [JsonPropertyName("certificate")]
        public InvoiceCertificateDTO Certificate { get; set; }



        [JsonIgnore]
        [ValidateNever]
        public TypeOfEnvironment TypeEnvironment { get; set; }


        [JsonIgnore]    
        [ValidateNever]
        public Country Country { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public State State { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public City City { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public TypeIdentification TypeIdentification { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public TypeContributor TypeContributor { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public TypeTaxRegime TypeTaxRegime { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public TypeFiscalResponsibility TypeFiscalResponsibility { get; set; }
    }
}
