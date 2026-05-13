using Cie_co.Aplication.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Persistence.UnitOfWork
{
    public interface ISaveCreditNoteUnitOfWork: IUnitOfWork
    {
         IBusinessRepository BusinessRepository {get;}
         ICustomerRepository CustomerRepository {get;}
         ITypeDocumentRepository TypeDocumentRepository {get;}
         IDocumentRepository DocumentRepository {get;}
         IDocumentDetailRepository DocumentDetailRepository {get;}
         IDocumentDetailTaxRepository DocumentDetailTaxRepository {get;}
         IDocumentDetailDiscountRepository DocumentDetailDiscountRepository {get;}
         IDocumentDetailChargeRepository DocumentDetailChargeRepository {get;}
         IDocumentResponseDianRepository ResponseDianInvoiceRepository {get;}
         IDocumentPDFRepository DocumentPDFRepository {get;}
         IDocumentXmlRepository DocumentXmlRepository {get;}
         IDocumentChargeRepository DocumentChargeRepository {get;}
         IDocumentDiscountRepository DocumentDiscountRepository {get;}
         IDocumentTaxRepository DocumentTaxRepository {get;}
    }
}
