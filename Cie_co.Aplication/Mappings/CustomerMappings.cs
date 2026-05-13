using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class CustomerMappings
    {
        public static Customer ToCustomer(this InvoiceCustomerDTO customer) => new Customer()
        {
            Name = customer.Name,
            Dni = customer.Dni,
            Address = customer.Address,
            Phone = customer.Phone,
            Email = customer.Email,
            CommercialRegistration = customer.CommercialRegistration,
            IdCountry = customer.Country.IdCountry,
            IdCountryNavigation = customer.Country,
            IdState = customer.State.IdState,
            IdStateNavigation = customer.State,
            IdCity = customer.City.IdCity,
            IdCityNavigation = customer.City,
            IdTypeIdentification = customer.TypeIdentification.IdTypeIdentification,
            IdTypeIdentificationNavigation = customer.TypeIdentification,
            IdTypeContributor = customer.TypeContributor.IdTypeContributor,
            IdTypeContributorNavigation = customer.TypeContributor,
            IdTypeTaxRegime = customer.TypeTaxRegime.IdTypeTaxRegime,
            IdTypeTaxRegimeNavigation = customer.TypeTaxRegime,
            IdTypeFiscalResponsibility = customer.TypeFiscalResponsibility.IdTypeFiscalResponsibility,     
            IdTypeFiscalResponsibilityNavigation = customer.TypeFiscalResponsibility,
            CreateDate = DateTime.Now,
        };

        
    }
}
