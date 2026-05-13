using Cie_co.Aplication.DTOs.Output;
using Cie_co.Aplication.ServicesWeb;
using Cie_co.Aplication.Statics;
using Cie_co.Aplication.Utils;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Infraestructure.Mappings;
using Cie_co.Infraestructure.Utils;
using ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.ServicesWeb.DianServiceWeb
{
    public class CustomerServiceDian : ICustomerServiceDian
    {
        public static string ENDPOINT_PRUEBAS = "https://vpfe-hab.dian.gov.co/WcfDianCustomerServices.svc";

        public static string ENDPOINT_PRODUCCION = "https://vpfe.dian.gov.co/WcfDianCustomerServices.svc";

        public string TypeEnvironmentCode { get; set; }

        public string RutaCertificado { get; set; }

        public string ClaveCertificado { get; set; }

        public X509Certificate2 Certificado { get; set; }


        public CustomerServiceDian()
        {
            TypeEnvironmentCode = TypeOfEnvironmentStatic.PRUEBAS;
        }       

        public void SetCertificado(X509Certificate2 certificado, string typeEnvironmentCode)
        {
            Certificado = certificado;
            TypeEnvironmentCode = typeEnvironmentCode;
        }

        private WcfDianCustomerServicesClient ObtenerClienteServicio()
        {
            var binding = new WSHttpBinding();
            binding.Security.Mode = SecurityMode.TransportWithMessageCredential;
            binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
            binding.Security.Message.ClientCredentialType = MessageCredentialType.Certificate;
            binding.Security.Message.AlgorithmSuite = SecurityAlgorithmSuite.Basic256Sha256; //
            binding.Security.Message.EstablishSecurityContext = false;
            binding.MaxReceivedMessageSize = 1024 * 1024 * 25;

            var url = TypeEnvironmentCode == TypeOfEnvironmentStatic.PRODUCCION ? ENDPOINT_PRODUCCION : ENDPOINT_PRUEBAS;
            var endpoint = new EndpointAddress(url);

            var client = new WcfDianCustomerServicesClient(binding, endpoint);

            client.ClientCredentials.ClientCertificate.Certificate = Certificado ?? new X509Certificate2(RutaCertificado, ClaveCertificado);

            var vsd = client.Endpoint.EndpointBehaviors.FirstOrDefault((i) => i.GetType().Namespace == "Microsoft.VisualStudio.Diagnostics.ServiceModelSink");
            if (vsd != null) client.Endpoint.EndpointBehaviors.Remove(vsd);

            return client;
        }

        public async Task<UploadDocumentResponseDto> EnviarSetDocumentos(List<byte[]> xmlFirmados)
        {
            var client = ObtenerClienteServicio();

            var files = new Dictionary<string, byte[]>();

            for (int x = 0; x < xmlFirmados.Count; x++)
            {
                var name = "document" + (x + 1).ToString("00") + ".xml";

                files.Add(name, xmlFirmados[x]);
            }

            var bytesZip = ZipHelper.Compress(files);         
            
            var uploadDocumentResponse = await client.SendBillAsyncAsync("documents.zip", bytesZip);

            return uploadDocumentResponse.ToUploadDocumentResponseDto();
        }

        public async Task<UploadDocumentResponseDto> EnviarSetPruebas(List<byte[]> xmlFirmados, string idSetPruebas)
        {
            var client = ObtenerClienteServicio();

            var files = new Dictionary<string, byte[]>();

            for (int x = 0; x < xmlFirmados.Count; x++)
            {
                var name = "document" + (x + 1).ToString("00") + ".xml";

                files.Add(name, xmlFirmados[x]);
            }

            var bytesZip = ZipHelper.Compress(files);

            var uploadDocumentResponse = await client.SendTestSetAsyncAsync("documents.zip", bytesZip, idSetPruebas);

            return uploadDocumentResponse.ToUploadDocumentResponseDto();
        }

        public async Task<DianResponseDto> EnviarDocumento(byte[] xmlFirmado)
        {
            var client = ObtenerClienteServicio();

            var bytesZip = ZipHelper.Compress(xmlFirmado, "document.xml");       
            
            var dianResponse = await client.SendBillSyncAsync("document.zip", bytesZip);

            return dianResponse.ToDianResponseDto();
        }

        public async Task<List<DianResponseDto>> ConsultarDocumentos(string zipKey)
        {
            var client = ObtenerClienteServicio();      
            
            var dianResponse = await client.GetStatusZipAsync(zipKey);
            var dianResponseList   = dianResponse.ToDianResponseDtoList();

            return dianResponseList;
        }

        public async Task<DianResponseDto> ConsultarDocumento(string uuid)
        {
            var client = ObtenerClienteServicio();

            var dianResponse = await client.GetStatusAsync(uuid);

            return dianResponse.ToDianResponseDto();
        }

        public async Task<DianResponseDto> EnviarEvento(byte[] xmlFirmado)
        {
            var client = ObtenerClienteServicio();

            var bytesZip = ZipHelper.Compress(xmlFirmado, "event.xml");

            var dianResponse = await client.SendEventUpdateStatusAsync(bytesZip);

            return dianResponse.ToDianResponseDto();
        }

        public async Task<EventResponseDto> ObtenerDocumentoXml(string uuid)
        {
            var client = ObtenerClienteServicio();

            var eventResponse = await client.GetXmlByDocumentKeyAsync(uuid);

            return eventResponse.ToEventResponseDto();
        }

        public async Task<NumberRangeResponseListDto> ObtenerRangosNumeracionAsync(string nit, string identificadorSoftware)
        {
            var client = ObtenerClienteServicio();

            var numberRangeResponseList = await client.GetNumberingRangeAsync(nit, nit, identificadorSoftware);

            return numberRangeResponseList.ToNumberRangeResponseListDto();
        }
    }
}
