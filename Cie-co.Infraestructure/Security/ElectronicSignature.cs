using Cie_co.Aplication.Security;
using FirmaXadesNet;
using FirmaXadesNet.Crypto;
using FirmaXadesNet.Signature.Parameters;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Cie_co.Infraestructure.Security
{
    public class ElectronicSignature : IElectronicSignature
    {
        private SignatoryRole RolFirmante { get; set; }

        private X509Certificate2 _certificate { get; set; }

      

        public byte[] SignInvoice(X509Certificate2 certificado, string xml, DateTime fecha)
        {
            var bytesXml = Encoding.UTF8.GetBytes(xml);
            this._certificate = certificado;

            return SignInvoice(bytesXml, fecha);
        }

        public byte[] SignCreditNote(X509Certificate2 certificado, string xml, DateTime fecha)
        {
            var bytesXml = Encoding.UTF8.GetBytes(xml);
            this._certificate = certificado;

            return SignCreditNote(bytesXml, fecha);
        }

        public byte[] SignInvoice(byte[] bytesXml, DateTime fecha)
        {
            var xpathExpression = new SignatureXPathExpression();
            xpathExpression.Namespaces.Add("fe", "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2");
            xpathExpression.Namespaces.Add("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");
            xpathExpression.Namespaces.Add("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
            xpathExpression.Namespaces.Add("ext", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");
            xpathExpression.Namespaces.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");
            xpathExpression.Namespaces.Add("sts", "dian:gov:co:facturaelectronica:Structures-2-1");
            xpathExpression.Namespaces.Add("xades", "http://uri.etsi.org/01903/v1.3.2#");
            xpathExpression.Namespaces.Add("xades141", "http://uri.etsi.org/01903/v1.4.1#");
            xpathExpression.XPathExpression = "/fe:Invoice/ext:UBLExtensions/ext:UBLExtension[2]/ext:ExtensionContent";

            return SignDocument(bytesXml, fecha, xpathExpression);
        }

        public byte[] SignCreditNote(byte[] bytesXml, DateTime fecha)
        {
            var xpathExpression = new SignatureXPathExpression();
            xpathExpression.Namespaces.Add("fe", "urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2");
            xpathExpression.Namespaces.Add("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");
            xpathExpression.Namespaces.Add("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
            xpathExpression.Namespaces.Add("ext", "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2");
            xpathExpression.Namespaces.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");
            xpathExpression.Namespaces.Add("sts", "dian:gov:co:facturaelectronica:Structures-2-1");
            xpathExpression.Namespaces.Add("xades", "http://uri.etsi.org/01903/v1.3.2#");
            xpathExpression.Namespaces.Add("xades141", "http://uri.etsi.org/01903/v1.4.1#");
            xpathExpression.XPathExpression = "/fe:CreditNote/ext:UBLExtensions/ext:UBLExtension[2]/ext:ExtensionContent";

            return SignDocument(bytesXml, fecha, xpathExpression);
        }

        protected byte[] SignDocument(byte[] bytesXml, DateTime fecha, SignatureXPathExpression xpathExpression)
        {
            var xadesService = new XadesService();

            var parametros = new SignatureParameters();
            parametros.SignatureMethod = SignatureMethod.RSAwithSHA256;
            parametros.DigestMethod = DigestMethod.SHA256;
            parametros.SigningDate = fecha;

            parametros.SignerRole = new SignerRole();
            var signerRole = RolFirmante == SignatoryRole.EMISOR ? "supplier" : "third party";
            parametros.SignerRole.ClaimedRoles.Add(signerRole);

            parametros.SignatureDestination = xpathExpression;

            parametros.SignaturePolicyInfo = new SignaturePolicyInfo();
            parametros.SignaturePolicyInfo.PolicyIdentifier = "https://facturaelectronica.dian.gov.co/politicadefirma/v2/politicadefirmav2.pdf";
            parametros.SignaturePolicyInfo.PolicyHash = "dMoMvtcG5aIzgYo0tIsSQeVJBDnUnfSOfBpxXrmor0Y=";
            parametros.SignaturePolicyInfo.PolicyDigestAlgorithm = DigestMethod.SHA256;

            parametros.SignaturePackaging = SignaturePackaging.ENVELOPED;
            parametros.DataFormat = new DataFormat { MimeType = "text/xml" };

            using (parametros.Signer = new Signer(_certificate))
            {
                using (var stream = new MemoryStream(bytesXml))
                {
                    var signatureDocument = xadesService.Sign(stream, parametros);

                    var output = new MemoryStream();
                    signatureDocument.Save(output);

                    return output.ToArray();
                }
            }
        }
    }
}
