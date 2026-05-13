using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class DocumentTaxMappings
    {
        public static DocumentTax ToDocumentTax(this InvoiceTaxDTO dto)
        => new DocumentTax
        {
            IdTypeTax = dto.TypeTax?.IdTypeTax,
            Percentage = decimal.TryParse(dto.Percentage, out var perc) ? perc : 0,
            Amount = dto.Amount,
            TaxBase = dto.TaxBase,
            PerUnit = dto.PerUnit,
            IdTypeTaxNavigation = dto.TypeTax,
            // Campos adicionales que no vienen en el DTO
            CreateBy = null,
            CreateDate = DateTime.Now
        };

    }
}
