using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using Cie_co.Aplication.Log;
using Cie_co.Aplication.Mappings;
using Cie_co.Aplication.Persistence.UnitOfWork;
using Cie_co.Aplication.Statics;
using Cie_co.Aplication.Utils;
using Cie_co.Domain.EntitiesDataBase;
using MediatR;
using System.Data;
using System.Text.Json;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.Save
{
    public class InvoiceSaveCommandHandler : IRequestHandler<InvoiceSaveCommand>
    {
        private readonly ISaveInvoiceUnitOfWork _saveInvoiceUnitOfWork;
        private readonly ILogAplication<InvoiceSaveCommandHandler> _logger;

        public InvoiceSaveCommandHandler(
            ISaveInvoiceUnitOfWork saveInvoiceUnitOfWork,
             ILogAplication<InvoiceSaveCommandHandler> logger
          )
        {
            _saveInvoiceUnitOfWork = saveInvoiceUnitOfWork;
            _logger = logger;
        }

        public async Task Handle(InvoiceSaveCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var invoice = request.InvoiceDTO;
                var dianResponse = request.DianResponseDto;
                var pdfBytes = request.pdfBytes;
                var xml = request.Xml;

                Business bussinnes = await BusinessExists(invoice);
                Customer customer = await CustomerExists(invoice, bussinnes);
                Document invoiceCreated = await SaveInvoice(invoice, bussinnes, customer);


                await SaveInvoiceDetail(invoice, invoiceCreated);
                await SaveReponseDian(invoiceCreated, dianResponse);
                await SaveInvoicePdf(invoiceCreated, pdfBytes);
                await SaveInvoiceXml(invoiceCreated, xml);
                await SaveInvoiceTaxes(invoice, invoiceCreated);
                await SaveInvoiceDiscounts(invoice, invoiceCreated);
                await SaveInvoiceCharges(invoice, invoiceCreated);

                await _saveInvoiceUnitOfWork.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                _logger.AddLineError(ex.Message);
            }
           
        }

        private async Task<Business> BusinessExists(InvoiceDTO invoice)
        {
            Business bussinnes = await _saveInvoiceUnitOfWork.BusinessRepository.GetByTaxIdAsync(invoice.Business.TaxId.Trim());

            if (bussinnes != null)
            {

                bussinnes.BusinessName = invoice.Business.Name;
                bussinnes.Address = invoice.Business.Address;
                bussinnes.IdCountry = invoice.Business.State.IdCountry;
                bussinnes.IdState = invoice.Business.State.IdState;
                bussinnes.IdCity = invoice.Business.City.IdCity;
                bussinnes.IdTypeIdentification = invoice.Business.TypeIdentification.IdTypeIdentification;
                bussinnes.Email = invoice.Business.Email;
                bussinnes.Phone = invoice.Business.Phone;
                bussinnes.IdTypeContributor = invoice.Business.TypeContributor.IdTypeContributor;
                bussinnes.IdTypeTaxRegime = invoice.Business.TypeTaxRegime.IdTypeTaxRegime;
                bussinnes.CommercialRegistration = invoice.Business.CommercialRegistration;
                bussinnes.PinSoftware = invoice.Business.PinSoftware;
                bussinnes.IdentificationSoftware = invoice.Business.IdentificationSoftware;
                bussinnes.TestSetIdentifier = invoice.Business.TestSetIdentifier;
                bussinnes.UpdateBy = "API";
                bussinnes.UpdateDate = DateTime.Now;
                bussinnes.IdTypeFiscalResponsibility = invoice.Business.TypeFiscalResponsibility.IdTypeFiscalResponsibility;

                await _saveInvoiceUnitOfWork.BusinessRepository.UpdateAsync(bussinnes);

            }
            else
            {
                bussinnes = new Business();
                bussinnes.BusinessName = invoice.Business.Name;
                bussinnes.TaxId = invoice.Business.TaxId.Trim();
                bussinnes.Address = invoice.Business.Address;
                bussinnes.IdCountry = invoice.Business.State.IdCountry;
                bussinnes.IdState = invoice.Business.State.IdState;
                bussinnes.IdCity = invoice.Business.City.IdCity;
                bussinnes.IdTypeIdentification = invoice.Business.TypeIdentification.IdTypeIdentification;
                bussinnes.Email = invoice.Business.Email;
                bussinnes.Phone = invoice.Business.Phone;
                bussinnes.IdTypeContributor = invoice.Business.TypeContributor.IdTypeContributor;
                bussinnes.IdTypeTaxRegime = invoice.Business.TypeTaxRegime.IdTypeTaxRegime;
                bussinnes.CommercialRegistration = invoice.Business.CommercialRegistration;
                bussinnes.PinSoftware = invoice.Business.PinSoftware;
                bussinnes.IdentificationSoftware = invoice.Business.IdentificationSoftware;
                bussinnes.TestSetIdentifier = invoice.Business.TestSetIdentifier;
                bussinnes.CreateBy = "API";
                bussinnes.CreateDate = DateTime.Now;
                bussinnes.IdTypeFiscalResponsibility = invoice.Business.TypeFiscalResponsibility.IdTypeFiscalResponsibility;

                await _saveInvoiceUnitOfWork.BusinessRepository.AddAsync(bussinnes);
            }

            return bussinnes;
        }

        private async Task<Customer> CustomerExists(InvoiceDTO invoice, Business Business)
        {
            Customer customer = await _saveInvoiceUnitOfWork.CustomerRepository.GetByDniAsync(invoice.Customer.Dni);

            if (customer != null)
            {

                customer.Name = invoice.Customer.Name;
                customer.Address = invoice.Customer.Address;
                customer.IdCountry = invoice.Customer.State.IdCountry;
                customer.IdState = invoice.Customer.State.IdState;
                customer.IdCity = invoice.Customer.City.IdCity;
                customer.IdTypeIdentification = invoice.Customer.TypeIdentification.IdTypeIdentification;
                customer.Email = invoice.Customer.Email;
                customer.Phone = invoice.Customer.Phone;
                customer.IdTypeContributor = invoice.Customer.TypeContributor.IdTypeContributor;
                customer.IdTypeTaxRegime = invoice.Customer.TypeTaxRegime.IdTypeTaxRegime;
                customer.CommercialRegistration = invoice.Customer.CommercialRegistration;
                customer.UpdateBy = "API";
                customer.UpdateDate = DateTime.Now;
                customer.IdTypeFiscalResponsibility = invoice.Customer.TypeFiscalResponsibility.IdTypeFiscalResponsibility;

                _saveInvoiceUnitOfWork.CustomerRepository.Update(customer);

            }
            else
            {
                customer = new Customer();
                customer.IdBusinessNavigation = Business;
                customer.Name = invoice.Customer.Name;
                customer.Dni = invoice.Customer.Dni;
                customer.Address = invoice.Customer.Address;
                customer.IdCountry = invoice.Customer.State.IdCountry;
                customer.IdState = invoice.Customer.State.IdState;
                customer.IdCity = invoice.Customer.City.IdCity;
                customer.IdTypeIdentification = invoice.Customer.TypeIdentification.IdTypeIdentification;
                customer.Email = invoice.Customer.Email;
                customer.Phone = invoice.Customer.Phone;
                customer.IdTypeContributor = invoice.Customer.TypeContributor.IdTypeContributor;
                customer.IdTypeTaxRegime = invoice.Customer.TypeTaxRegime.IdTypeTaxRegime;
                customer.CommercialRegistration = invoice.Customer.CommercialRegistration;
                customer.CreateBy = "API";
                customer.CreateDate = DateTime.Now;
                customer.IdTypeFiscalResponsibility = invoice.Customer.TypeFiscalResponsibility.IdTypeFiscalResponsibility;

                await _saveInvoiceUnitOfWork.CustomerRepository.AddAsync(customer);
            }


            return customer;
        }

        private async Task<Document> SaveInvoice(InvoiceDTO invoice, Business Business, Customer Customer)
        {
            Document newDocument = new Document();
            newDocument.IdBusinessNavigation = Business;
            newDocument.IdCustomerNavigation = Customer;
            newDocument.Number = invoice.InvoiceNumber;
            newDocument.CufeCude = invoice.Cufe;
            newDocument.Login = "API";
            newDocument.PaidAmount = invoice.Totals.TotalPayable;
            newDocument.IdTypeDocument = (await _saveInvoiceUnitOfWork.TypeDocumentRepository.GetByCodeAsync(TypeDocumentStatic.FACTURA_VENTA_NACIONAL)).IdTypeDocument;
            newDocument.RegistrationDate = invoice.Date;
            newDocument.CreateBy = "API";
            newDocument.CreateDate = DateTime.Now;
            newDocument.UUIDSecurityAlgorithm = invoice.UUIDSecurityAlgorithm;
            newDocument.ExpirationDate = invoice.ExpirationDate;

            await _saveInvoiceUnitOfWork.DocumentRepository.AddAsync(newDocument);

            return newDocument;
        }


        private async Task SaveInvoiceDetail(InvoiceDTO invoice, Document invoiceCreated)
        {

            foreach (var item in invoice.Products)
            {
                DocumentDetail newDocumentDetail = new DocumentDetail();
                
                newDocumentDetail.IdDocumentNavigation = invoiceCreated;
                newDocumentDetail.ProductCode = item.Code;
                newDocumentDetail.ProductName = item.Name;
                newDocumentDetail.ProductDescription = item.Description;
                newDocumentDetail.ProductBrand = item.Brand;
                newDocumentDetail.ProductModel = item.Model;
                newDocumentDetail.IdTypeMeasure = item.TypeMeasure.IdTypeMeasure;
                newDocumentDetail.UnitPrice = (long?)item.UnitPrice;
                newDocumentDetail.Quantity = item.Quantity;
                newDocumentDetail.TotalPrice = item.TotalPrice;
                newDocumentDetail.CreateBy = "API";
                newDocumentDetail.CreateDate = DateTime.Now;
                newDocumentDetail.IdTypeCodeActualPrice = item.TypeCodeActualPrice.IdTypeCodeActualPrice;
                newDocumentDetail.ActuaUnitPrice = item.ActualUnitPrice;
                newDocumentDetail.Annotation = item.Annotation;
                newDocumentDetail.NitMandante = item.NitMandante;
                newDocumentDetail.IdTypeProductCode = item.TypeProductCode.IdTypeProductCode;

                var totalTax = item.Taxes
                              .Select(d => d.Amount)
                              .Sum();

                var totalDiscount = item.Discounts
                             .Select(d => d.Amount)
                             .Sum();

                var totalCharge = item.Charges
                             .Select(d => d.Amount)
                             .Sum();

                newDocumentDetail.TotalTaxes = totalTax;
                newDocumentDetail.TotalDiscounts = totalDiscount;
                newDocumentDetail.TotalCharges = totalCharge;

                await _saveInvoiceUnitOfWork.DocumentDetailRepository.AddAsync(newDocumentDetail);

                SaveInvoiceDetailTax(item.Taxes, newDocumentDetail);
                SaveInvoiceDetailDiscount(item.Discounts, newDocumentDetail);
                SaveInvoiceDetailCharge(item.Charges, newDocumentDetail);
            }

        }

        private async Task SaveInvoiceDetailTax(ICollection<InvoiceTaxDTO> invoiceTaxDTOs, DocumentDetail InvoiceDetail)
        {
            foreach (var item in invoiceTaxDTOs)
            {
                DocumentDetailTax newDocumentDetailTax = new DocumentDetailTax();

                newDocumentDetailTax.IdDocumentDetailNavigation = InvoiceDetail;
                newDocumentDetailTax.IdTypeTax = item.TypeTax.IdTypeTax;
                newDocumentDetailTax.Percentage = decimal.Parse(item.Percentage);
                newDocumentDetailTax.Amount = item.Amount;
                newDocumentDetailTax.TaxBase = item.TaxBase;
                newDocumentDetailTax.PerUnit = item.PerUnit;
                newDocumentDetailTax.CreateBy = "API";
                newDocumentDetailTax.CreateDate = DateTime.Now;

                await _saveInvoiceUnitOfWork.DocumentDetailTaxRepository.AddAsync(newDocumentDetailTax);


            }
        }

        private async Task SaveInvoiceDetailDiscount(ICollection<InvoiceDiscountDTO> invoiceDetailDiscount, DocumentDetail InvoiceDetail)
        {
            foreach (var item in invoiceDetailDiscount)
            {
                DocumentDetailDiscount newDocumentDetailTax = new DocumentDetailDiscount();

                newDocumentDetailTax.IdDocumentDetailNavigation = InvoiceDetail;
                newDocumentDetailTax.IdTypeDiscount = item.TypeDiscount.IdTypeDiscount;
                newDocumentDetailTax.Percentage = decimal.Parse(item.Percentage);
                newDocumentDetailTax.Amount = item.Amount;
                newDocumentDetailTax.DiscountBase = item.DiscountBase;
                newDocumentDetailTax.CreateBy = "API";
                newDocumentDetailTax.CreateDate = DateTime.Now;

                await _saveInvoiceUnitOfWork.DocumentDetailDiscountRepository.AddAsync(newDocumentDetailTax);
            }
        }

        private async Task SaveInvoiceDetailCharge(ICollection<InvoiceChargeDTO> invoiceDetailCharge, DocumentDetail InvoiceDetail)
        {
            foreach (var item in invoiceDetailCharge)
            {
                DocumentDetailCharge newDocumentDetailCharge = new DocumentDetailCharge();

                newDocumentDetailCharge.IdDocumentDetailNavigation = InvoiceDetail;
                newDocumentDetailCharge.IdTypeDetailedCharge = item.TypeDetailedCharge.IdTypeDetailedCharge;
                newDocumentDetailCharge.Percentage = decimal.Parse(item.Percentage);
                newDocumentDetailCharge.Amount = item.Amount;
                newDocumentDetailCharge.ChargeBase = item.ChargeBase;
                newDocumentDetailCharge.CreateBy = "API";
                newDocumentDetailCharge.CreateDate = DateTime.Now;

                await _saveInvoiceUnitOfWork.DocumentDetailChargeRepository.AddAsync(newDocumentDetailCharge);
            }
        }

        private async Task SaveInvoiceTaxes(InvoiceDTO invoiceDTOs, Document invoiceCreated)
        {
            foreach (var taxSummary in SummaryHelper.GetTaxSummary(invoiceDTOs.Products.Select(x => x.ToDocumentDetail()).ToList()))
            {
                DocumentTax documentTax = new DocumentTax();
                documentTax.IdDocumentNavigation = invoiceCreated;
                documentTax.IdTypeTax = taxSummary.IdTypeTax;
                documentTax.Percentage = taxSummary.Percentage;
                documentTax.Amount = taxSummary.Amount;
                documentTax.TaxBase = taxSummary.TaxBase;
                documentTax.CreateBy = "API";
                documentTax.CreateDate = DateTime.Now;

                await _saveInvoiceUnitOfWork.DocumentTaxRepository.AddAsync(documentTax);
            }
        }

        private async Task SaveInvoiceDiscounts(InvoiceDTO invoiceDTOs, Document invoiceCreated)
        {
            foreach (var discountSummary in SummaryHelper.GetDiscountSummary(invoiceDTOs.Products.Select(x => x.ToDocumentDetail()).ToList()))
            {
                DocumentDiscount documentDiscount = new DocumentDiscount();
                documentDiscount.IdDocumentNavigation = invoiceCreated;
                documentDiscount.IdTypeDiscount = discountSummary.IdTypeDiscount;
                documentDiscount.Percentage = discountSummary.Percentage;
                documentDiscount.Amount = discountSummary.Amount;
                documentDiscount.DiscountBase = discountSummary.DiscountBase;
                documentDiscount.CreateBy = "API";
                documentDiscount.CreateDate = DateTime.Now;

                await _saveInvoiceUnitOfWork.DocumentDiscountRepository.AddAsync(documentDiscount);
            }
        }

        private async Task SaveInvoiceCharges(InvoiceDTO invoiceDTOs, Document invoiceCreated)
        {
            foreach (var chargeSummary in SummaryHelper.GetChargeSummary(invoiceDTOs.Products.Select(x => x.ToDocumentDetail()).ToList()))
            {
                DocumentCharge documentCharge = new DocumentCharge();
                documentCharge.IdDocumentNavigation = invoiceCreated;
                documentCharge.IdTypeDetailedCharge = chargeSummary.IdTypeDetailedCharge;
                documentCharge.Percentage = chargeSummary.Percentage;
                documentCharge.Amount = chargeSummary.Amount;
                documentCharge.ChargeBase = chargeSummary.ChargeBase;
                documentCharge.CreateBy = "API";
                documentCharge.CreateDate = DateTime.Now;

                await _saveInvoiceUnitOfWork.DocumentChargeRepository.AddAsync(documentCharge);
            }
        }

        private async Task SaveReponseDian(Document invoiceCreated, DianResponseDto dianResponseDto)
        {
            DocumentResponseDian responseDianInvoice = new DocumentResponseDian();
            responseDianInvoice.IdDocumentNavigation = invoiceCreated;
            responseDianInvoice.DianReponse = JsonSerializer.Serialize(dianResponseDto);

            await _saveInvoiceUnitOfWork.ResponseDianInvoiceRepository.AddAsync(responseDianInvoice);
        }

        private async Task SaveInvoicePdf(Document invoiceCreated, byte[] bytes)
        {
            DocumentPDF documentPDF = new DocumentPDF();
            documentPDF.IdDocumentNavigation = invoiceCreated;
            documentPDF.pdfBytes = bytes;

            await _saveInvoiceUnitOfWork.DocumentPDFRepository.AddAsync(documentPDF);
        }

        private async Task SaveInvoiceXml(Document invoiceCreated, string xml)
        {
            DocumentXml invoiceXml = new DocumentXml();
            invoiceXml.IdDocumentNavigation = invoiceCreated;
            invoiceXml.Xml = xml;

            await _saveInvoiceUnitOfWork.DocumentXmlRepository.AddAsync(invoiceXml);
        }

    }
}
