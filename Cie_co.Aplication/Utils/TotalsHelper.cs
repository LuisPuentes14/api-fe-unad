using Cie_co.Aplication.DTOs.Input;
using Cie_co.Aplication.DTOs.Output;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Utils
{
    public static class TotalsHelper 
    {

        public static TotalsDTO CalculateTotals(List<InvoiceProductDTO> listProducts)
        {

            decimal grossValue = listProducts.Sum(p => p.UnitPrice * p.Quantity);

            decimal totaldiscounts = listProducts
                .SelectMany(p => p.Discounts)
                .Sum(d => d.Amount);

            decimal totalCharges = listProducts
                .SelectMany(p => p.Charges)
                .Sum(c => c.Amount);

            decimal totalImpuestos = listProducts
                .SelectMany(p => p.Taxes)
                .Where(i => !i.IsTaxWithholding)
                .Sum(i => i.Amount);

            decimal impuestosRetenidos = listProducts
                .SelectMany(p => p.Taxes)
                .Where(i => i.IsTaxWithholding)
                .Sum(i => i.Amount);

            // Base Imponible = suma de todas las bases imponibles de impuestos no retenidos
            decimal taxBase = listProducts
                .SelectMany(p => p.Taxes)
                .Where(i => !i.IsTaxWithholding)
                .Sum(i => i.TaxBase);

            // ValorBrutoConImpuestos = valor comercial + tributos no retenidos
            decimal GrossValueIncludingTaxes = grossValue + totalImpuestos;

            // TotalPagable = valorBrutoConImpuestos - descuentos + cargos
            decimal totalPayable = GrossValueIncludingTaxes - totaldiscounts + totalCharges;

            return new TotalsDTO
            {
                GrossValue = grossValue,
                TaxableBase = taxBase,
                GrossValueWithTaxes = GrossValueIncludingTaxes,
                Discounts = totaldiscounts,
                Charges = totalCharges,
                TotalPayable = totalPayable
            };


        }

       
    }
}
