using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Persistence.Repositories
{
    public interface IDocumentPDFRepository
    {
        Task AddAsync(DocumentPDF documentPDF);

        Task<DocumentPDF> GetByIdAsync(long id);
    }
}   
