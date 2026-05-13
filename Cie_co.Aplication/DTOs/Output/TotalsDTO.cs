using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class TotalsDTO
    {
        /// <summary>
        /// Total valor bruto, suma de los valores brutos de las líneas.
        /// </summary>
        public decimal GrossValue { get; set; }

        /// <summary>
        ///  Base imponible para el cálculo de los tributos.
        ///  La base imponible es la cantidad sobre la cual se calcula el impuesto aplicable.
        /// </summary>
        public decimal TaxableBase { get; set; }

        /// <summary>
        /// Total de Valor Bruto más tributos.
        /// </summary>
        public decimal GrossValueWithTaxes { get; set; }

        /// <summary>
        /// Suma de todos los descuentos globales aplicados al documento.
        /// </summary>
        public decimal Discounts { get; set; }

        /// <summary>
        /// Suma de todos los cargos globales aplicados al documento.
        /// </summary>
        public decimal Charges { get; set; }

        /// <summary>
        /// Anticipo total del documento.
        /// </summary>
        public decimal AdvancePayment { get; set; }

        /// <summary>
        /// Valor total del documento.
        /// Suma de Valor Bruto más tributos - Valor del Descuento Total + Valor del Cargo Total - Valor del Anticipo Total.
        /// </summary>
        public decimal TotalPayable { get; set; }


    }
}
