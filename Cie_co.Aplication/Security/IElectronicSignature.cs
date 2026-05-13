using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Security
{
    public interface IElectronicSignature
    {

        byte[] SignInvoice(X509Certificate2 certificado, string xml, DateTime fecha);

        byte[] SignCreditNote(X509Certificate2 certificado, string xml, DateTime fecha);
    }
}
