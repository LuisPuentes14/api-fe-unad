using Cie_co.Domain.EntitiesDIAN;
using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class Document
{
    public long IdDocument { get; set; }

    public long? IdBusiness { get; set; }

    public string? Number { get; set; }

    public string? CufeCude { get; set; }

    public string? Login { get; set; }

    public long? IdClient { get; set; }

    public decimal PaidAmount { get; set; }

    public string? Note { get; set; }

    public long IdTypeDocument { get; set; }

    public DateTime? RegistrationDate { get; set; }

    public long? IdConceptCreditNote { get; set; }

    public long? IdDocumentReference { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UUIDSecurityAlgorithm { get; set; }

    public DateTime? ExpirationDate { get; set; }

    public virtual ICollection<DocumentCharge> DocumentCharges { get; set; } = new List<DocumentCharge>();

    public virtual TypeDocument IdTypeDocumentNavigation { get; set; } = null!;

    public virtual ICollection<DocumentDetail> InvoiceDetails { get; set; } = new List<DocumentDetail>();

    public virtual ICollection<DocumentDiscount> InvoiceDiscounts { get; set; } = new List<DocumentDiscount>();

    public virtual ICollection<DocumentPayment> PaymentInvoices { get; set; } = new List<DocumentPayment>();

    public virtual ICollection<DocumentTax> DocumentTaxes { get; set; } = new List<DocumentTax>();

    public virtual ICollection<DocumentResponseDian> ResponseDianInvoices { get; set; } = new List<DocumentResponseDian>();

    public virtual ICollection<DocumentPDF> DocumentPDFs { get; set; } = new List<DocumentPDF>();

    public virtual ICollection<DocumentXml> DocumentXmls { get; set; } = new List<DocumentXml>();

    public virtual ConceptCreditNote IdConceptCreditNoteNavigation { get; set; } = null!;

    public virtual Document IdDocumentNavigation { get; set; } = null!;

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual Business IdBusinessNavigation { get; set; } = new Business();

    public virtual Customer IdCustomerNavigation { get; set; } = new Customer();
}
