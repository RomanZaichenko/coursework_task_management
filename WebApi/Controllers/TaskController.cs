using Microsoft.AspNetCore.Mvc;
using Core.Models;
using Core.Interfaces; // Додаємо посилання на інтерфейси
using System.Security.Claims;

namespace WebApi.Controllers
{
  // Змінюємо маршрут, щоб він включав projectId, як у ваших тестах
  [Route("api/projects/{projectId}/tasks")]
  [ApiController]
  public class TaskController : ControllerBase
  {
    // Замість AppDbContext використовуємо інтерфейс сервісу
    private readonly ITaskService _service;

    // Конструктор приймає ITaskService (вирішує конфлікт з тестами)
    public TaskController(ITaskService service)
    {
      _service = service;
    }

    // Допоміжний метод для отримання ID поточного користувача
    private Guid CurrentUserId
    {
      get
      {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        // Якщо claim немає, повертаємо Empty (або можна кидати помилку 401)
        return idClaim != null ? Guid.Parse(idClaim) : Guid.Empty;
      }
    }

    // GET: api/projects/{projectId}/tasks
    [HttpGet]
    public async Task<IActionResult> GetAll(Guid projectId)
    {
      var tasks = await _service.GetTasksAsync(projectId);
      return Ok(tasks);
    }

    // GET: api/projects/{projectId}/tasks/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid projectId, Guid id)
    {
      var task = await _service.GetTaskByIdAsync(projectId, id);
      return task is null ? NotFound() : Ok(task);
    }

    // POST: api/projects/{projectId}/tasks
    [HttpPost]
    public async Task<IActionResult> Create(Guid projectId, TaskItem item)
    {
      try
      {
        // Передаємо логіку створення у сервіс
        var createdTask = await _service.CreateTaskAsync(projectId, item, CurrentUserId);

        // CreatedAtAction формує правильний заголовок Location
        return CreatedAtAction(nameof(Get), new { projectId = projectId, id = createdTask.Id }, createdTask);
      }
      catch (ArgumentException ex)
      {
        return BadRequest(ex.Message);
      }
    }

    // PUT: api/projects/{projectId}/tasks/{id}/status
    // У вашому інтерфейсі є ChangeStatusAsync, тому використовуємо його
    [HttpPut("{id}/status")]
    public async Task<IActionResult> ChangeStatus(Guid projectId, Guid id, [FromBody] Core.Models.TaskStatus newStatus)
    {
      try
      {
        await _service.ChangeStatusAsync(projectId, id, newStatus, CurrentUserId);
        return NoContent();
      }
      catch (KeyNotFoundException)
      {
        return NotFound();
      }
    }

    // DELETE: api/projects/{projectId}/tasks/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid projectId, Guid id)
    {
      try
      {
        await _service.DeleteTaskAsync(projectId, id, CurrentUserId);
        return NoContent();
      }
      catch (KeyNotFoundException)
      {
        return NotFound();
      }
    }
  }
}