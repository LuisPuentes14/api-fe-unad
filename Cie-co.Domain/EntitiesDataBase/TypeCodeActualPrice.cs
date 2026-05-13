using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Domain.EntitiesDataBase
{
    public class TypeCodeActualPrice
    {
        public long IdTypeCodeActualPrice { get; set; }

        public string? Code { get; set; }

        public string Name { get; set; } = null!;

        public virtual ICollection<DocumentDetail> InvoiceDetails { get; set; } = new List<DocumentDetail>();
    }
}
