using WebApi.Controllers;
using Core.Interfaces;
using Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

public class TaskControllerTests
{
  private readonly Mock<ITaskService> _serviceMock;
  private readonly TaskController _controller;

  // Зберігаємо фіксовані ID для тестів
  private readonly Guid _userId;
  private readonly Guid _projectId;

  public TaskControllerTests()
  {
    _serviceMock = new Mock<ITaskService>();
    _controller = new TaskController(_serviceMock.Object);

    // 1. Налаштування фейкового користувача (Context)
    _userId = Guid.NewGuid();
    _projectId = Guid.NewGuid();

    var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
    {
            new Claim(ClaimTypes.NameIdentifier, _userId.ToString())
    }, "mock"));

    _controller.ControllerContext = new ControllerContext()
    {
      HttpContext = new DefaultHttpContext() { User = user }
    };
  }

  // ======================================================
  // GET TASKS (GetTasksAsync)
  // ======================================================
  [Fact]
  public async Task GetAll_ReturnsOk_WithList()
  {
    // Arrange
    var expectedTasks = new List<TaskItem>
        {
            new TaskItem { Id = Guid.NewGuid(), Title = "Test Task" }
        };

    // Налаштовуємо мок під конкретний ProjectId
    _serviceMock.Setup(s => s.GetTasksAsync(_projectId))
                .ReturnsAsync(expectedTasks);

    // Act
    // Припускаємо, що метод контролера приймає projectId
    var result = await _controller.GetAll(_projectId);

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result);
    var returnTasks = Assert.IsAssignableFrom<IEnumerable<TaskItem>>(okResult.Value);
    Assert.Single(returnTasks);
  }

  // ======================================================
  // GET BY ID (GetTaskByIdAsync)
  // ======================================================
  [Fact]
  public async Task Get_ReturnsOk_WhenFound()
  {
    // Arrange
    var taskId = Guid.NewGuid();
    var expectedTask = new TaskItem { Id = taskId, Title = "Test" };

    _serviceMock.Setup(s => s.GetTaskByIdAsync(_projectId, taskId))
                .ReturnsAsync(expectedTask);

    // Act
    var result = await _controller.Get(_projectId, taskId);

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result);
    var returnTask = Assert.IsType<TaskItem>(okResult.Value);
    Assert.Equal(taskId, returnTask.Id);
  }

  [Fact]
  public async Task Get_ReturnsNotFound_WhenNull()
  {
    // Arrange
    var taskId = Guid.NewGuid();

    _serviceMock.Setup(s => s.GetTaskByIdAsync(_projectId, taskId))
                .ReturnsAsync((TaskItem?)null);

    // Act
    var result = await _controller.Get(_projectId, taskId);

    // Assert
    Assert.IsType<NotFoundResult>(result);
  }

  // ======================================================
  // CREATE (CreateTaskAsync)
  // ======================================================
  [Fact]
  public async Task Create_ReturnsCreated_WhenValid()
  {
    // Arrange
    var inputTask = new TaskItem { Title = "New Task" };
    var createdTask = new TaskItem { Id = Guid.NewGuid(), Title = "New Task" };

    // Mock очікує передачу correct userId, який ми задали в конструкторі
    _serviceMock.Setup(s => s.CreateTaskAsync(_projectId, inputTask, _userId))
                .ReturnsAsync(createdTask);

    // Act
    var result = await _controller.Create(_projectId, inputTask);

    // Assert
    var createdResult = Assert.IsType<CreatedAtActionResult>(result);
    Assert.Equal(createdTask.Id, createdResult.RouteValues?["id"]);
  }

  // ======================================================
  // CHANGE STATUS (ChangeStatusAsync)
  // ======================================================
  [Fact]
  public async Task ChangeStatus_ReturnsNoContent()
  {
    // Arrange
    var taskId = Guid.NewGuid();
    var newStatus = Core.Models.TaskStatus.InProgress; // Приклад enum

    _serviceMock.Setup(s => s.ChangeStatusAsync(_projectId, taskId, newStatus, _userId))
                .Returns(Task.CompletedTask);

    // Act
    // Припускаємо, що метод контролера називається UpdateStatus або ChangeStatus
    var result = await _controller.ChangeStatus(_projectId, taskId, newStatus);

    // Assert
    Assert.IsType<NoContentResult>(result);
  }

  // ======================================================
  // DELETE (DeleteTaskAsync)
  // ======================================================
  [Fact]
  public async Task Delete_ReturnsNoContent()
  {
    // Arrange
    var taskId = Guid.NewGuid();

    _serviceMock.Setup(s => s.DeleteTaskAsync(_projectId, taskId, _userId))
                .Returns(Task.CompletedTask);

    // Act
    var result = await _controller.Delete(_projectId, taskId);

    // Assert
    Assert.IsType<NoContentResult>(result);
  }
}