using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class Business
{
    public long IdBusiness { get; set; }

    public string? BusinessName { get; set; }

    public string? TaxId { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? CurrencySymbol { get; set; }

    public string? LogoName { get; set; }

    public string? LogoUrl { get; set; }

    public string? CommercialRegistration { get; set; }

    public long? IdCountry { get; set; }

    public long? IdState { get; set; }

    public long? IdCity { get; set; }

    public long? IdTypeIdentification { get; set; }

    public long? IdTypeContributor { get; set; }

    public long? IdTypeTaxRegime { get; set; }

    public long? IdTypeFiscalResponsibility { get; set; }

    public string? IdentificationSoftware { get; set; }

    public string? PinSoftware { get; set; }

    public string? TestSetIdentifier { get; set; }

    public long? IdTypeEnvironment { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();

    public virtual City? IdCityNavigation { get; set; }

    public virtual Country? IdCountryNavigation { get; set; }

    public virtual State? IdStateNavigation { get; set; }

    public virtual TypeContributor? IdTypeContributorNavigation { get; set; }

    public virtual TypeOfEnvironment? IdTypeEnvironmentNavigation { get; set; }

    public virtual TypeFiscalResponsibility? IdTypeFiscalResponsibilityNavigation { get; set; }

    public virtual TypeIdentification? IdTypeIdentificationNavigation { get; set; }

    public virtual TypeTaxRegime? IdTypeTaxRegimeNavigation { get; set; }

    public virtual ICollection<NumberRange> NumberRanges { get; set; } = new List<NumberRange>();
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
