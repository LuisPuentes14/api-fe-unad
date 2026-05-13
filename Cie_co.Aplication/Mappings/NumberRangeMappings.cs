using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class NumberRangeMappings
    {
        public static NumberRange ToNumberRange(this InvoiceNumberRangeDTO dto)
        {
            if (dto == null) return null;

            return new NumberRange
            {             
                TechnicalKey = dto.TechnicalKey,
                ResolutionNumber = dto.ResolutionNumber,
                ResolutionDate = string.IsNullOrEmpty(dto.ResolutionDate) ? null : DateTime.Parse(dto.ResolutionDate),
                StartDate = string.IsNullOrEmpty(dto.StartDate) ? null : DateTime.Parse(dto.StartDate),
                EndDate = string.IsNullOrEmpty(dto.EndDate) ? null : DateTime.Parse(dto.EndDate),

                Prefix = dto.Prefix,

                StartNumber = string.IsNullOrEmpty(dto.StartNumber) ? 0 : long.Parse(dto.StartNumber),
                EndNumber = string.IsNullOrEmpty(dto.EndNumber) ? 0 : long.Parse(dto.EndNumber),
                CurrentNumber = string.IsNullOrEmpty(dto.CurrentNumber) ? 0 : long.Parse(dto.CurrentNumber),

                IdTypeDocument = dto.TypeDocument != null ? dto.TypeDocument.IdTypeDocument : 0,

                RegisterDate = DateTime.UtcNow
            };
        }

        
    }
}
