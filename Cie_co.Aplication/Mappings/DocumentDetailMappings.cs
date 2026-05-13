using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class DocumentDetailMappings
    {
        public static DocumentDetail ToDocumentDetail(this InvoiceProductDTO entity)
            => new DocumentDetail()
            {
                ProductCode = entity.Code,
                ProductName = entity.Name,
                ProductDescription = entity.Description,
                ProductBrand = entity.Brand,
                ProductModel = entity.Model,

                // El DTO trae el código y el Id del tipo de medida
                IdTypeMeasure = entity.TypeMeasure.IdTypeMeasure,
                IdTypeMeasureNavigation = entity.TypeMeasure,

                // El DTO define UnitPrice como decimal, pero en la entidad es long? y ActuaUnitPrice como decimal
                UnitPrice = (long?)entity.UnitPrice,
                ActuaUnitPrice = entity.ActualUnitPrice,

                IdTypeCodeActualPrice = entity.TypeCodeActualPrice.IdTypeCodeActualPrice,
                IdTypeCodeActualPriceNavigation = entity.TypeCodeActualPrice,

                Quantity = entity.Quantity, // int → decimal (conversión implícita)
                TotalPrice = entity.TotalPrice,

                Annotation = entity.Annotation,
                NitMandante = entity.NitMandante,

                IdTypeProductCodeNavigation = entity.TypeProductCode,
                DocumentDetailTaxes = entity.Taxes.Select(x => x.ToDocumentDetailTax()).ToList(),
                DocumentDetailCharges = entity.Charges.Select(x => x.ToDocumentDetailCharge()).ToList(),
                DocumentDetailDiscounts = entity.Discounts.Select(x => x.ToDocumentDetailDiscount()).ToList(),
            };


        
    }

}
