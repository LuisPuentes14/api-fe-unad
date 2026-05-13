using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Security
{
    public interface IAesEncryption
    {
        void SetkeyIv(string key, string iv);
        string Encrypt(string plainText);
        string Decrypt(string cipherText);
    }
}
