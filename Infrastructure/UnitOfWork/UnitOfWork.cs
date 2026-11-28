
using Core.Entities;
using Core.Interfaces.Repositories;
using Core.Interfaces.UnitOfWork;
using Infrastructure.Data;
using Infrastructure.Repositories;

namespace Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public ITaskRepository Tasks { get; }

    public IGenericRepository<Project> Projects { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;

        Tasks = new TaskRepository(context);
        Projects = new GenericRepository<Project>(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
