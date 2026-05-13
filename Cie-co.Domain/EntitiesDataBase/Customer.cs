using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class Customer
{
    public long IdCustomer { get; set; }

    public long? IdBusiness { get; set; }

    public string? Name { get; set; }

    public string? Dni { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public string? CommercialRegistration { get; set; }

    public long? IdCountry { get; set; }

    public long? IdState { get; set; }

    public long? IdCity { get; set; }

    public long? IdTypeIdentification { get; set; }

    public long? IdTypeContributor { get; set; }

    public long? IdTypeTaxRegime { get; set; }

    public long? IdTypeFiscalResponsibility { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual Business? IdBusinessNavigation { get; set; }

    public virtual City? IdCityNavigation { get; set; }

    public virtual Country? IdCountryNavigation { get; set; }

    public virtual State? IdStateNavigation { get; set; }

    public virtual TypeContributor? IdTypeContributorNavigation { get; set; }

    public virtual TypeFiscalResponsibility? IdTypeFiscalResponsibilityNavigation { get; set; }

    public virtual TypeIdentification? IdTypeIdentificationNavigation { get; set; }

    public virtual TypeTaxRegime? IdTypeTaxRegimeNavigation { get; set; }

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
}
