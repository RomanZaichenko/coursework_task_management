using Core.Models;

namespace Core.Interfaces
{
  public interface ITaskService
  {
    Task<TaskItem> CreateTaskAsync(Guid projectId, TaskItem task, Guid currentUserId);
    Task<IEnumerable<TaskItem>> GetTasksAsync(Guid projectId);
    Task<TaskItem?> GetTaskByIdAsync(Guid projectId, Guid taskId);
    Task ChangeStatusAsync(Guid projectId, Guid taskId, Models.TaskStatus newStatus,
                           Guid currentUserId);
    Task DeleteTaskAsync(Guid projectId, Guid taskId, Guid currentUserId);
  }
}
