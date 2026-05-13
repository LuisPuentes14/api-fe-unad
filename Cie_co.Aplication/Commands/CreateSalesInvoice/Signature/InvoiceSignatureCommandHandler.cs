
using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.Security;
using Cie_co.Aplication.Utils;
using MediatR;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.Signature
{
    public class InvoiceSignatureCommandHandler : IRequestHandler<InvoiceSignatureCommand, byte[]>
    {
        private readonly IElectronicSignature _electronicSignature;
        private readonly IAesEncryption _aesEncryption;

        public InvoiceSignatureCommandHandler(IElectronicSignature electronicSignature,
            IAesEncryption aesEncryption
            )
        {
            _electronicSignature = electronicSignature;
            _aesEncryption = aesEncryption;
        }

        public async Task<byte[]> Handle(InvoiceSignatureCommand request, CancellationToken cancellationToken)
        {
            string xmlIvoice = request.xmlInvoice;
            InvoiceDTO invoice = request.InvoiceDTO;

            var certificate =
                CertificateHelper.GetCertificate(
                    invoice.Business.Certificate.FileBase64,
                    _aesEncryption.Decrypt(invoice.Business.Certificate.Password)
                    );

            var signedXml = _electronicSignature.SignInvoice(certificate, request.xmlInvoice, invoice.Date);

            return signedXml;
        }
    }
}
