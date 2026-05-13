using Cie_co.Aplication.DTOs.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.ServicesWeb
{
    public interface ICustomerServiceDian
    {
        void SetCertificado(X509Certificate2 certificado, string typeEnvironmentCode);
        Task<UploadDocumentResponseDto> EnviarSetDocumentos(List<byte[]> xmlFirmados);

        Task<UploadDocumentResponseDto> EnviarSetPruebas(List<byte[]> xmlFirmados, string idSetPruebas);

        Task<DianResponseDto> EnviarDocumento(byte[] xmlFirmado);

        Task<List<DianResponseDto>> ConsultarDocumentos(string zipKey);

        Task<DianResponseDto> ConsultarDocumento(string uuid);

        Task<DianResponseDto> EnviarEvento(byte[] xmlFirmado);

        Task<EventResponseDto> ObtenerDocumentoXml(string uuid);

        Task<NumberRangeResponseListDto> ObtenerRangosNumeracionAsync(string nit, string identificadorSoftware);

    }
}
