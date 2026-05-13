using Cie_co.Aplication.BuildPDFs;
using Cie_co.Aplication.Commands.CreateSalesInvoice.Build;
using Cie_co.Aplication.Commands.CreateSalesInvoice.Save;
using Cie_co.Aplication.Commands.CreateSalesInvoice.Send;
using Cie_co.Aplication.Commands.CreateSalesInvoice.SendSetTest;
using Cie_co.Aplication.Commands.CreateSalesInvoice.Signature;
using Cie_co.Aplication.Commands.CreateSalesInvoice.Validation;
using Cie_co.Aplication.DTOs.Output;
using Cie_co.Aplication.Security;
using Cie_co.Aplication.Utils;
using MediatR;
using System.Security.Cryptography.X509Certificates;

namespace Cie_co.Aplication.Commands.CreateSalesInvoice
{

    public class CreateSalesInvoiceCommandHandler : IRequestHandler<CreateSalesInvoiceCommand, InvoiceResponseDTO>
    {
        private readonly IMediator _mediator;
        private readonly IAesEncryption _aesEncryption;
        private readonly ISalesInvoicePdfBuilder _salesInvoicePdfBuilder;
        private readonly PdfBase64Helper _pdfBase64Helper;

        public CreateSalesInvoiceCommandHandler(
            IMediator mediator,
            IAesEncryption aesEncryption,
            ISalesInvoicePdfBuilder salesInvoicePdfBuilder,
            PdfBase64Helper pdfBase64Helper
            )
        {
            _mediator = mediator;
            _aesEncryption = aesEncryption;
            _salesInvoicePdfBuilder = salesInvoicePdfBuilder;
            _pdfBase64Helper = pdfBase64Helper;
        }

        /// <summary>
        /// Maneja la creación de una factura de venta electrónica.
        /// Se encarga de validar, construir, firmar, enviar, guardar en base de datos
        /// y generar la representación en PDF de la factura.
        /// </summary>
        /// <param name="request">Comando que contiene la información de la factura (<see cref="InvoiceDTO"/>).</param>
        /// <param name="cancellationToken">Token para manejar cancelación asíncrona.</param>
        /// <returns>
        /// Un objeto <see cref="InvoiceResponseDTO"/> que contiene:
        /// - La respuesta de la DIAN.
        /// - La representación en PDF codificada en Base64.
        /// - El número de factura.
        /// - El CUFE (código único de factura electrónica).
        /// </returns>
        public async Task<InvoiceResponseDTO> Handle(CreateSalesInvoiceCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar la factura según las reglas de negocio y normativas de la DIAN.
            await _mediator.Send(new InvoiceValidationCommand(request.InvoiceDTO));

            // 2. Construir la factura en formato XML a partir de la información recibida.
            string xmlInvoice = await _mediator.Send(new InvoiceBuildCommand(request.InvoiceDTO));

            // 3. Firmar digitalmente el XML de la factura usando el certificado del negocio.
            byte[] xmlInvoiceSignedBytes = await _mediator.Send(new InvoiceSignatureCommand(request.InvoiceDTO, xmlInvoice));

            // 4. Desencriptar la contraseña del certificado digital del negocio.
            var certPassword = _aesEncryption.Decrypt(request.InvoiceDTO.Business.Certificate.Password);

            // 5. Obtener el certificado digital a partir del archivo Base64 y la contraseña desencriptada.
            X509Certificate2 certificate2 =
                CertificateHelper.GetCertificate(request.InvoiceDTO.Business.Certificate.FileBase64, certPassword);

            // 6. Enviar la factura firmada a la DIAN:
            //    - Si está en ambiente de pruebas (TestSet) se envía como factura de prueba.
            //    - Si está en ambiente de producción, se envía como factura real.
            DianResponseDto dianResponseDto = request.InvoiceDTO.Business.TestSet
                ? await _mediator.Send(new InvoiceSendTestCommand(request.InvoiceDTO, xmlInvoiceSignedBytes, certificate2))
                : await _mediator.Send(new InvoiceSendCommand(request.InvoiceDTO, xmlInvoiceSignedBytes, certificate2));

            // 7. Generar la representación visual de la factura en formato HTML
            //    y convertirla en un archivo PDF.
            string html = _salesInvoicePdfBuilder.BuildPdf(request.InvoiceDTO);
            byte[] pdfBytes = await _pdfBase64Helper.ConvertHtmlToPdf(html);

            // 8. Guardar en la base de datos la factura junto con la respuesta de la DIAN.
            await _mediator.Send(new InvoiceSaveCommand(request.InvoiceDTO, dianResponseDto, pdfBytes, xmlInvoice));           

            // 9. Construir el objeto de respuesta con la información de la DIAN,
            //    el PDF en Base64, el número de la factura y el CUFE.
            InvoiceResponseDTO invoiceResponseDto = new InvoiceResponseDTO
            {
                DianResponse = dianResponseDto,
                PdfBase64 = _pdfBase64Helper.ConvertPdfToBase64(pdfBytes),
                InvoiceNumber = request.InvoiceDTO.InvoiceNumber,
                cufe = request.InvoiceDTO.Cufe
            };

            // 10. Retornar la respuesta final al cliente.
            return invoiceResponseDto;
        }

    }
}
