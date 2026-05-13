using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using Cie_co.Aplication.Security;
using Cie_co.Aplication.ServicesWeb;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.SendSetTest
{
    public class InvoiceSendTestCommandHandler : IRequestHandler<InvoiceSendTestCommand, DianResponseDto>
    {
        private readonly IElectronicSignature _electronicSignature;
        private readonly ICustomerServiceDian _customerServiceDian;

        public InvoiceSendTestCommandHandler(
            IElectronicSignature electronicSignature,
            ICustomerServiceDian customerServiceDian
          )
        {
            _electronicSignature = electronicSignature;
            _customerServiceDian = customerServiceDian;
        }

        public async Task<DianResponseDto> Handle(InvoiceSendTestCommand request, CancellationToken cancellationToken)
        {
            byte[] xmlIvoice = request.xmlInvoice;
            InvoiceDTO invoice = request.InvoiceDTO;
            X509Certificate2 certificate = request.certificate;      

            // Enviar el XML firmado a la DIAN
            var documents = new List<byte[]>() { xmlIvoice };

            _customerServiceDian.SetCertificado(certificate, invoice.Business.TypeEnvironmentCode);
            UploadDocumentResponseDto uploadDocumentResponseDto = await _customerServiceDian.EnviarSetPruebas(documents, invoice.Business.TestSetIdentifier);
            
            DianResponseDto dianResponseDto = (await _customerServiceDian.ConsultarDocumentos(uploadDocumentResponseDto.ZipKey)).FirstOrDefault();

            return dianResponseDto;

        }
    }
}
