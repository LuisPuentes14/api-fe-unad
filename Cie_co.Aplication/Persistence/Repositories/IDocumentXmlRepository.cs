using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Persistence.Repositories
{
    public interface IDocumentXmlRepository
    {
        Task AddAsync(DocumentXml invoice);

        Task<DocumentXml> GetByIdAsync(long id);
    }
}
