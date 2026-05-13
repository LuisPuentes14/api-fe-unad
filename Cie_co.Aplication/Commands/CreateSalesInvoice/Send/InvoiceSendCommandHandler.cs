using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using Cie_co.Aplication.Security;
using Cie_co.Aplication.ServicesWeb;
using Cie_co.Aplication.Statics;
using Cie_co.Domain.EntitiesDataBase;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice.Send
{
    public class InvoiceSendCommandHandler : IRequestHandler<InvoiceSendCommand, DianResponseDto>
    {
        private readonly ICustomerServiceDian _customerServiceDian;

        public InvoiceSendCommandHandler(
            IElectronicSignature electronicSignature,
            ICustomerServiceDian customerServiceDian
          )
        {
            _customerServiceDian = customerServiceDian;
        }

        public async Task<DianResponseDto> Handle(InvoiceSendCommand request, CancellationToken cancellationToken)
        {
            byte[] xmlIvoice = request.xmlInvoice;
            InvoiceDTO invoice = request.InvoiceDTO;
            X509Certificate2 certificate = request.certificate;

            try
            {
                // Enviar el XML firmado a la DIAN
                _customerServiceDian.SetCertificado(certificate, invoice.Business.TypeEnvironmentCode);
                DianResponseDto dianResponse = await _customerServiceDian.EnviarDocumento(xmlIvoice);

                return dianResponse;
            }
            catch (Exception ex)
            {
                throw new HttpRequestException( $"{MessagesStatic.ERROR_COMUNICATION_DIAN}:  {ex.Message}") ;
            }        
        }
    }
}
