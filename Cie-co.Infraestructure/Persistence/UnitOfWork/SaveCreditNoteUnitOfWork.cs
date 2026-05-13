using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Aplication.Persistence.UnitOfWork;
using Cie_co.Infraestructure.Persistence.Contexts;
using Cie_co.Infraestructure.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Persistence.UnitOfWork
{
    public class SaveCreditNoteUnitOfWork : UnitOfWork, ISaveCreditNoteUnitOfWork
    {
        public IBusinessRepository BusinessRepository { get; private set; }
        public ICustomerRepository CustomerRepository { get; private set; }
        public ITypeDocumentRepository TypeDocumentRepository { get; private set; }
        public IDocumentRepository DocumentRepository { get; private set; }
        public IDocumentDetailRepository DocumentDetailRepository { get; private set; }
        public IDocumentDetailTaxRepository DocumentDetailTaxRepository { get; private set; }
        public IDocumentDetailDiscountRepository DocumentDetailDiscountRepository { get; private set; }
        public IDocumentDetailChargeRepository DocumentDetailChargeRepository { get; private set; }
        public IDocumentResponseDianRepository ResponseDianInvoiceRepository { get; private set; }
        public IDocumentPDFRepository DocumentPDFRepository { get; private set; }
        public IDocumentXmlRepository DocumentXmlRepository { get; private set; }
        public IDocumentChargeRepository DocumentChargeRepository { get; private set; }
        public IDocumentDiscountRepository DocumentDiscountRepository { get; private set; }
        public IDocumentTaxRepository DocumentTaxRepository { get; private set; }

        public SaveCreditNoteUnitOfWork(CieCoContext context) : base(context)
        {
            BusinessRepository = new BusinessRepository(context);
            CustomerRepository = new CustomerRepository(context);
            TypeDocumentRepository = new TypeDocumentRepository(context);
            DocumentRepository = new DocumentRepository(context);
            DocumentDetailRepository = new DocumentDetailRepository(context);
            DocumentDetailTaxRepository = new DocumentDetailTaxRepository(context);
            DocumentDetailDiscountRepository = new DocumentDetailDiscountRepository(context);
            DocumentDetailChargeRepository = new DocumentDetailChargeRepository(context);
            DocumentDetailDiscountRepository = new DocumentDetailDiscountRepository(context);
            DocumentDetailChargeRepository = new DocumentDetailChargeRepository(context);
            ResponseDianInvoiceRepository = new DocumentResponseDianRepository(context);
            DocumentPDFRepository = new DocumentPDFRepository(context);
            DocumentXmlRepository = new DocumentXmlRepository(context);
            DocumentChargeRepository = new DocumentChargeRepository(context);
            DocumentDiscountRepository = new DocumentDiscountRepository(context);
            DocumentTaxRepository = new DocumentTaxRepository(context);

        }
    }
}
