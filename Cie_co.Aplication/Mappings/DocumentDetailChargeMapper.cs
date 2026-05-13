using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class DocumentDetailChargeMapper
    {
        public static DocumentDetailCharge ToDocumentDetailCharge(this InvoiceChargeDTO dto)
        {
            if (dto == null) return null;

            return new DocumentDetailCharge
            {             

                IdTypeDetailedCharge = dto.TypeDetailedCharge?.IdTypeDetailedCharge,
                Percentage = string.IsNullOrEmpty(dto.Percentage) ? 0 : decimal.Parse(dto.Percentage),
                Amount = dto.Amount,
                ChargeBase = dto.ChargeBase,

                CreateDate = DateTime.UtcNow,
                IdTypeDetailedChargeNavigation = dto.TypeDetailedCharge
            };
        }

        
    }
}
