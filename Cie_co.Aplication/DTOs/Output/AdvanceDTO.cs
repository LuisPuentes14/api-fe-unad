using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class AdvanceDTO
    {
        /// <summary>
        /// Identificador (interno) del anticipo.
        /// </summary>
        public string Identifier { get; set; } = "NP" + DateTime.Now.Ticks.ToString();

        /// <summary>
        /// Valor del anticipo.
        /// </summary>
        public decimal Value { get; set; }

        /// <summary>
        /// Fecha en la cual el pago fue realizado.
        /// </summary>
        public DateTime PaymentDate { get; set; }

        /// <summary>
        /// Fecha en la cual el pago fue recibido.
        /// </summary>
        public DateTime DatePaymentReceived { get; set; }

        /// <summary>
        /// Instrucciones relativas al pago.
        /// </summary>
        public string Instructions { get; set; }
    }
}
