using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Persistence.Repositories
{
    public interface IDocumentRepository
    {
        Task AddAsync(Document invoice);

        Task<Document> GetByIdBussinesAndNumberAsync(long idBussine, string number);
        Task<Document> GetByIdBussinesAndNumberAndCufeAsync(long idBussine, string number, string cufe);
    }
}
