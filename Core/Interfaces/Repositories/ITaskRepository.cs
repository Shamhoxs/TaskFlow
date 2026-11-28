using Core.Entities;

namespace Core.Interfaces.Repositories;

public interface ITaskRepository : IGenericRepository<TaskItem>
{
    Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(int projectId);
}