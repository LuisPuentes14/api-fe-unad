using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Domain.EntitiesDataBase
{
    public class ConceptCreditNote
    {
        public long IdConceptCreditNote { get; set; }

        public string? Code { get; set; }

        public string Description { get; set; } = null!;

        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    }
}
