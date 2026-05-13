using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class DocumentDetailDiscountMappings
    {
        public static DocumentDetailDiscount ToDocumentDetailDiscount(this InvoiceDiscountDTO dto)
        {
            if (dto == null) return null;

            return new DocumentDetailDiscount
            {               

                IdTypeDiscount = dto.TypeDiscount?.IdTypeDiscount,
                Percentage = string.IsNullOrEmpty(dto.Percentage) ? 0 : decimal.Parse(dto.Percentage),
                Amount = dto.Amount,
                DiscountBase = dto.DiscountBase,

                CreateDate = DateTime.UtcNow,
                IdTypeDiscountNavigation = dto.TypeDiscount
            };
        }

       

    }
}
