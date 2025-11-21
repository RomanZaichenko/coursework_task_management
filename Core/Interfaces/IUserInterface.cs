using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
  public interface IUserInterface
  {
    Task<bool> IsProjectMemberAsync(Guid projectId, Guid userId);
    Task<bool> CanEditTaskAsync(Guid projectId, Guid userId, TaskItem task);
    Task<bool> CanChangeStatusAsync(Guid projectId, Guid userId, TaskItem task);
    Task<bool> CanDeleteTaskAsync(Guid projectId, Guid userId, TaskItem task);
  }
}
