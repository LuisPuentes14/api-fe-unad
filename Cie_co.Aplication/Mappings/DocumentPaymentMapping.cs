using Cie_co.Aplication.DTOs.Input;
using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Mappings
{
    public static class DocumentPaymentMapping
    {
        public static Domain.EntitiesDataBase.DocumentPayment ToDocumentPayment(this InvoicePaymentDetailsDTO dto)
         => new Domain.EntitiesDataBase.DocumentPayment
         {
             IdTypeFormPayment = dto.TypePaymentForm.IdTypeFormPayment,
             IdTypePaymentMethods = dto.TypePaymentMethod.IdTypePaymentMethods,

             // Las navegaciones (si decides incluirlas)
             IdTypeFormPaymentNavigation = dto.TypePaymentForm,
             IdTypePaymentMethodsNavigation = dto.TypePaymentMethod,

             // Los demás campos no vienen en el DTO
             PaidAmount = null,     // lo asignas después si lo necesitas
             CreateBy = null,       // idem
             CreateDate = DateTime.Now, // podrías setear la fecha actual
                                        // Identifier ya tiene un valor por defecto en la entidad
         };

        
    }
}
