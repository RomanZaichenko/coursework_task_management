using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
  public enum TaskStatus { ToDo, InProgress, Done }
  public enum TaskPriority { Low, Medium, High }
  public class TaskItem
  {
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public Guid CreatorId { get; set; }
    public Guid? AsigneeId { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime? CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; } 
  }
}
