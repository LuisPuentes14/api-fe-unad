using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Statics
{
    public static class TypeOperationCreditNote
    {
        /// <summary>
        /// Nota Crédito que referencia una factura electrónica.
        /// </summary>
        public const string CON_REFERENCIA_FE = "20";

        /// <summary>
        /// Nota Crédito sin referencia a facturas*.
        /// </summary>
        public const string SIN_REFERENCIA_FACTURA = "22";

        /// <summary>
        /// Nota Crédito para facturación electrónica V1 (Decreto 2242).
        /// </summary>
        public const string PARA_FE_V1 = "23";
    }
}
