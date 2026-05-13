using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;

namespace Cie_co.Aplication.Mappings
{
    public static class BusinessMappings
    {

        public static Business ToBusiness(this InvoiceBusinessDTO business) => new Business()
        {
            BusinessName = business.Name,
            TaxId = business.TaxId,
            Address = business.Address,
            Phone = business.Phone,
            Email = business.Email,
            CommercialRegistration = business.CommercialRegistration,
            IdCountry = business.Country.IdCountry,
            IdCountryNavigation = business.Country,
            IdState = business.State.IdState,
            IdStateNavigation = business.State,
            IdCity = business.City.IdCity,
            IdCityNavigation = business.City,
            IdTypeIdentification = business.TypeIdentification.IdTypeIdentification,
            IdTypeIdentificationNavigation = business.TypeIdentification,
            IdTypeContributor = business.TypeContributor.IdTypeContributor,
            IdTypeContributorNavigation = business.TypeContributor,
            IdTypeTaxRegime = business.TypeTaxRegime.IdTypeTaxRegime,
            IdTypeTaxRegimeNavigation = business.TypeTaxRegime,
            IdTypeFiscalResponsibility = business.TypeFiscalResponsibility.IdTypeFiscalResponsibility,
            IdTypeFiscalResponsibilityNavigation = business.TypeFiscalResponsibility,
            IdentificationSoftware = business.IdentificationSoftware,
            PinSoftware = business.PinSoftware,
            IdTypeEnvironment = business.TypeEnvironment.IdTypeEnvironment,
            CreateDate = DateTime.Now,
            NumberRanges = new List<NumberRange>
                            {
                                business.NumberRange.ToNumberRange()
                            }
        };


        


    }
}