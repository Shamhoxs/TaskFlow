using Core.Entities;
using Core.Interfaces.Repositories;

namespace Core.Interfaces.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    ITaskRepository Tasks { get; }

    IGenericRepository<Project> Projects { get; }

    Task<int> SaveChangesAsync();
}