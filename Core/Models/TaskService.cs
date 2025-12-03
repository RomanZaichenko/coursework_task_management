using Core.Interfaces;
using Core.Models;

namespace Core.Services
{
  public class TaskService
  {
    private readonly ITaskRepository _repo;

    public TaskService(ITaskRepository repo)
    {
      _repo = repo;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
      return await _repo.GetAllAsync();
    }

    public async Task<TaskItem> GetByIdAsync(Guid id)
    {
      var task = await _repo.GetByIdAsync(id);
      if (task == null)
        throw new KeyNotFoundException("Task not found");

      return task;
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
      if (string.IsNullOrWhiteSpace(task.Title))
        throw new ArgumentException("Title is required");

      return await _repo.CreateAsync(task);
    }

    public async Task UpdateAsync(TaskItem task)
    {
      var success = await _repo.UpdateAsync(task);
      if (!success)
        throw new KeyNotFoundException("Task not found");
    }

    public async Task DeleteAsync(Guid id)
    {
      var success = await _repo.DeleteAsync(id);
      if (!success)
        throw new KeyNotFoundException("Task not found");
    }
  }
}
