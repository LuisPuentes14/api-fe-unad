using Cie_co.Aplication.Statics;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class DocumentReferenceDTO
    {
        public string Number { get; set; }
        public string Cufe { get; set; }
        public string CufeAlgorithm { get; set; }
        public TypeDocument TypeDocument { get; set; }
        public DateTime Date { get; set; }

        /// <summary>
        /// Indica si se refiere a una factura.
        /// </summary>
        public bool IsInvoice
        {
            get
            {
                return TypeDocument.Code == TypeDocumentStatic.FACTURA_VENTA_NACIONAL ||
                        TypeDocument.Code == TypeDocumentStatic.FACTURA_EXPORTACION ||
                        TypeDocument.Code == TypeDocumentStatic.FACTURA_CONTINGENCIA_FACTURADOR ||
                        TypeDocument.Code == TypeDocumentStatic.FACTURA_CONTINGENCIA_DIAN;
            }
        }

        /// <summary>
        /// Indica si se refiere a una nota de crédito.
        /// </summary>
        public bool IsCreditNote
        {
            get
            {
                return TypeDocument.Code == TypeDocumentStatic.NOTA_CREDITO;
            }
        }

        /// <summary>
        /// Indica si se refiere a una nota de débito.
        /// </summary>
        public bool IsDebitNote
        {
            get
            {
                return TypeDocument.Code == TypeDocumentStatic.NOTA_CREDITO;
            }
        }

    }
}
