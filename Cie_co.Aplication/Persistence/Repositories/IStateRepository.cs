using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Persistence.Repositories
{
    public interface IStateRepository
    {
        Task<State?> GetByCodeAsync(string code);
    }
}
