using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.DTOs.Output
{
    public class TermsDeliveryDTO
    {
        public string SpecialTerms { get; set; }
        public DeliveryCondition deliveryCondition { get; set; }

    }
}
