using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class DocumentChargeMappings
    {
        public static DocumentCharge ToDocumentCharge(this InvoiceChargeDTO dto)
       => new DocumentCharge
       {
           IdTypeDetailedCharge = dto.TypeDetailedCharge?.IdTypeDetailedCharge,
           Percentage = decimal.TryParse(dto.Percentage, out var perc) ? perc : 0,
           Amount = dto.Amount,
           ChargeBase = dto.ChargeBase,
           IdTypeDetailedChargeNavigation = dto.TypeDetailedCharge,       
           // Campos adicionales no presentes en el DTO
           CreateBy = null,
           CreateDate = DateTime.Now,
          
       };
    }
}
