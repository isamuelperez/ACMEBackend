using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ACME.Domain.Interfaces
{
    public interface IUnitOfWorkRepository
    {
        IGenericRepository<T> GenericRepository<T>() where T : class;
        Task BeginTransaction();
        Task Commit();
        Task Rollback();
    }
}
