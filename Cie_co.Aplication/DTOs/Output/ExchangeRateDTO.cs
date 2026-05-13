using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class ExchangeRateDTO
    {
        /// <summary>
        /// Moneda del documento.
        /// </summary>
        public TypeCurrency Origin { get; set; }

        /// <summary>
        /// Debe ser peso colombiano.
        /// </summary>
        public TypeCurrency Destination { get; set; } 

        /// <summary>
        /// Tasa de cambio aplicada.
        /// </summary>
        public decimal Change { get; set; }

        /// <summary>
        /// Fecha de la tasa.
        /// </summary>
        public DateTime Date { get; set; }
    }
}
