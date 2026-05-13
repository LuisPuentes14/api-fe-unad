using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Utils
{
    public static class SummaryHelper
    {

        public static List<DocumentTax> GetTaxSummary(List<DocumentDetail> documentDetails)
        {
            // Obtenemos todos los impuestos de todos los detalles
            var allTaxes = documentDetails
                .SelectMany(d => d.DocumentDetailTaxes)
                .ToList();

            // Agrupamos por tipo de impuesto y porcentaje
            var taxSummary = allTaxes
                .GroupBy(t => new { t.IdTypeTax, t.Percentage })
                .Select(g => new DocumentTax
                {
                    IdTypeTax = g.Key.IdTypeTax,
                    Percentage = g.Key.Percentage,
                    TaxBase = g.Sum(x => x.TaxBase),
                    Amount = g.Sum(x => x.Amount),
                    PerUnit = g.Sum(x => x.PerUnit),
                    IdTypeTaxNavigation = g.First().IdTypeTaxNavigation, // Mantener la referencia
                    CreateBy = "system",        // o usuario actual
                    CreateDate = DateTime.Now   // fecha actual
                })
                .ToList();

            return taxSummary;
        }

        public static List<DocumentDiscount> GetDiscountSummary(List<DocumentDetail> documentDetails)
        {
            // Obtenemos todos los impuestos de todos los detalles
            var allDiscount = documentDetails
                .SelectMany(d => d.DocumentDetailDiscounts)
                .ToList();

            // Agrupamos por tipo de impuesto y porcentaje
            var discountSummary = allDiscount
                .GroupBy(t => new { t.IdTypeDiscount, t.Percentage })
                .Select(g => new DocumentDiscount
                {
                    IdTypeDiscount = g.Key.IdTypeDiscount,
                    Percentage = g.Key.Percentage,
                    DiscountBase = g.Sum(x => x.DiscountBase),
                    Amount = g.Sum(x => x.Amount),                   
                    IdTypeDiscountNavigation = g.First().IdTypeDiscountNavigation, // Mantener la referencia
                    CreateBy = "system",        // o usuario actual
                    CreateDate = DateTime.Now   // fecha actual
                })
                .ToList();

            return discountSummary;
        }

        public static List<DocumentCharge> GetChargeSummary(List<DocumentDetail> documentDetails)
        {
            // Obtenemos todos los impuestos de todos los detalles
            var allDiscount = documentDetails
                .SelectMany(d => d.DocumentDetailCharges)
                .ToList();

            // Agrupamos por tipo de impuesto y porcentaje
            var discountSummary = allDiscount
                .GroupBy(t => new { t.IdTypeDetailedCharge, t.Percentage })
                .Select(g => new DocumentCharge
                {
                    IdTypeDetailedCharge = g.Key.IdTypeDetailedCharge,
                    Percentage = g.Key.Percentage,
                    ChargeBase = g.Sum(x => x.ChargeBase),
                    Amount = g.Sum(x => x.Amount),
                    IdTypeDetailedChargeNavigation = g.First().IdTypeDetailedChargeNavigation, // Mantener la referencia
                    CreateBy = "system",        // o usuario actual
                    CreateDate = DateTime.Now   // fecha actual
                })
                .ToList();

            return discountSummary;
        }

    }
}
