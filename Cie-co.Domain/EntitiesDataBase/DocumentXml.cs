using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Domain.EntitiesDataBase
{
    public class DocumentXml
    {
        public long IdDocumentXml { get; set; }
        public long IdDocument { get; set; }
        public string Xml { get; set; }

        public DateTime creatDate = DateTime.Now;
        public virtual Document? IdDocumentNavigation { get; set; }
    }
}
