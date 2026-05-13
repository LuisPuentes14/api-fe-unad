using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class DocumentDetailTaxMappings
    {
        public static DocumentDetailTax ToDocumentDetailTax(this InvoiceTaxDTO dto)
        {         

            return new DocumentDetailTax
            {           

                IdTypeTax = dto.TypeTax?.IdTypeTax,
                Percentage = string.IsNullOrEmpty(dto.Percentage) ? 0 : decimal.Parse(dto.Percentage),
                Amount = dto.Amount,
                TaxBase = dto.TaxBase,
                PerUnit = dto.PerUnit,

                CreateDate = DateTime.UtcNow,
                IdTypeTaxNavigation = dto.TypeTax
            };
        }


        
    }
}
