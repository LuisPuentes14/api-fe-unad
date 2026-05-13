using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Utils
{
    public static class CertificateHelper
    {

        public static X509Certificate2 GetCertificate(string certificateBase64, string password)
        {
            var certBytes = Convert.FromBase64String(certificateBase64);
            var cert = new X509Certificate2(certBytes, password);

            return cert;

        }

    }
}
