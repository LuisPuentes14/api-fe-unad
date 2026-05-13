using Cie_co.Aplication.Builders;
using Cie_co.Aplication.Mappings;
using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Aplication.Utils;
using MediatR;
using QRCoder;
using SkiaSharp;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.Build
{
    public class InvoiceBuildCommandHandler : IRequestHandler<InvoiceBuildCommand, string>
    {

    
        private readonly ITypeDocumentRepository _typeDocumentRepository;
        private readonly ITypeTaxRepository _typeTaxRepository;
        private readonly ITypeFormPaymentRepository _typeFormPaymentRepository;
        private readonly ITypePaymentMethodRepository _typePaymentMethodRepository;
        private readonly ITypeOfEnvironmentRepository _typeOfEnvironmentRepository;
        private readonly ITypeOperationInvoiceRepository _typeOperationInvoiceRepository;
        private readonly ITypeCurrencyRepository _typeCurrencyRepository;


        public InvoiceBuildCommandHandler(
           
            ITypeDocumentRepository typeDocumentRepository,      
            ITypeTaxRepository typeTaxRepository,
            ITypeOfEnvironmentRepository typeOfEnvironmentRepository,
            ITypeCurrencyRepository typeCurrencyRepository,
            ITypeOperationInvoiceRepository typeOperationInvoiceRepository,
            ITypeFormPaymentRepository typeFormPaymentRepository,
            ITypePaymentMethodRepository typePaymentMethodRepository
           )
        {
            _typeDocumentRepository = typeDocumentRepository;
            _typeTaxRepository = typeTaxRepository;
            _typeOfEnvironmentRepository = typeOfEnvironmentRepository;
            _typeCurrencyRepository = typeCurrencyRepository;
            _typeOperationInvoiceRepository = typeOperationInvoiceRepository;
            _typeFormPaymentRepository = typeFormPaymentRepository;
            _typePaymentMethodRepository = typePaymentMethodRepository;       
        }


        public async Task<string> Handle(InvoiceBuildCommand request, CancellationToken cancellationToken)
        {
            var invoice = request.InvoiceDTO;

            var typeOfEnvironment = await _typeOfEnvironmentRepository.GetByCodeAsync(invoice.Business.TypeEnvironmentCode); // ambiete de recibido en el request
            var typeDocument = await _typeDocumentRepository.GetByCodeAsync("01"); // Factura de venta
            var typeOperation = await _typeOperationInvoiceRepository.GetByCodeAsync("10"); // Estandar 
            var typeCurrency = await _typeCurrencyRepository.GetByCodeAsync(invoice.TypeCurrency); // Peso colombiano
            var typeTax = await _typeTaxRepository.GetByCodeAsync("01"); // IVA
            var typeFormPayment = await _typeFormPaymentRepository.GetByCodeAsync(invoice.PaymentDetails.FormCode); // Forma de pago
            var typePaymentMethod = await _typePaymentMethodRepository.GetByCodeAsync(invoice.PaymentDetails.MethodCode); // Metodo de pago
            var invoiceNumber = $"{invoice.Business.NumberRange.Prefix}{invoice.Business.NumberRange.CurrentNumber}";

            request.InvoiceDTO.InvoiceNumber = invoiceNumber;

            InvoiceBuilder invoiceBuilder = new InvoiceBuilder(typeOfEnvironment, typeDocument, typeOperation);
            invoiceBuilder.WithNumber(invoiceNumber);
            invoiceBuilder.WithDate(invoice.Date);
            invoiceBuilder.WithExpiration(invoice.ExpirationDate);
            invoiceBuilder.WithCurrency(typeCurrency);
            invoiceBuilder.WithExtensionDian(invoice.Business.ToBusiness());
            invoiceBuilder.WithEmitter(invoice.Business.ToBusiness(), typeTax);
            invoiceBuilder.WhitCustomer(invoice.Customer.ToCustomer(), typeTax);

            foreach (var product in invoice.Products)
            {
                invoiceBuilder.AddLine(product.ToDocumentDetail());               
            }

            foreach (var taxSummary in SummaryHelper.GetTaxSummary(invoice.Products.Select(x => x.ToDocumentDetail()).ToList()))
            {
                invoiceBuilder.AddTaxSummary(taxSummary);
            }

            foreach (var chargeSummary in SummaryHelper.GetChargeSummary(invoice.Products.Select(x => x.ToDocumentDetail()).ToList()))
            {
                invoiceBuilder.AddCharge(chargeSummary);
            }

            foreach (var discountSummary in SummaryHelper.GetDiscountSummary(invoice.Products.Select(x => x.ToDocumentDetail()).ToList()))
            {
                invoiceBuilder.AddDiscount(discountSummary);
            }

            var totals = TotalsHelper.CalculateTotals(invoice.Products);

            request.InvoiceDTO.Totals = totals;

            invoiceBuilder.WithTotals(totals);
            invoiceBuilder.WithPaymentDetails(invoice.PaymentDetails.ToDocumentPayment());

            string cufe = string.Empty;
            invoiceBuilder.AssignCUFE(invoice.Business.NumberRange.TechnicalKey, invoice.Business.PinSoftware, out cufe);

            request.InvoiceDTO.UUIDSecurityAlgorithm = invoiceBuilder.Invoice.UUID.schemeName;

            request.InvoiceDTO.Cufe = cufe;

            var textQR =  invoiceBuilder.GenerateQRText2(typeOfEnvironment.Code);
            request.InvoiceDTO.QRBase64 = GenerateQRBase64(textQR);

            var builtInvoice = invoiceBuilder.Get();
            var xmlIvoice = builtInvoice.SerializeXmlDocument().ToXmlString();

            return xmlIvoice;
        }

        private string GenerateQRBase64(string text)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            using var pngQr = new PngByteQRCode(qrCodeData);

            byte[] bytes = pngQr.GetGraphic(20);
            return Convert.ToBase64String(bytes);
        }
    }
}
