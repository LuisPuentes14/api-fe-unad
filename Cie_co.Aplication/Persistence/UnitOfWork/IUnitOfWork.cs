using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Persistence.UnitOfWork
{
    public  interface IUnitOfWork: IDisposable
    {
        // El método central del patrón Unit of Work
        // Retorna el número de filas afectadas
        Task<int> SaveChangesAsync();

        // Opcional: Para manejo explícito de transacciones
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
