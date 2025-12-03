using WebApi.Controllers;
using Core.Interfaces;
using Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;


public class TaskControllerTests
{
  private readonly Mock<ITaskService> _serviceMock;
  private readonly TaskController _controller;

  private readonly Guid _userId;
  private readonly Guid _projectId;

  public TaskControllerTests()
  {
    _serviceMock = new Mock<ITaskService>();
    _controller = new TaskController(_serviceMock.Object);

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
  // GET ALL
  // ======================================================
  [Fact]
  public async Task GetAll_ReturnsOk_WithList()
  {
    // Arrange
    var expectedTasks = new List<TaskItem>
        {
            new TaskItem { Id = Guid.NewGuid(), Title = "Test Task" }
        };

    _serviceMock.Setup(s => s.GetTasksAsync(_projectId))
                .ReturnsAsync(expectedTasks);

    // Act
    var result = await _controller.GetAll(_projectId);

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result);
    var returnTasks = Assert.IsAssignableFrom<IEnumerable<TaskItem>>(okResult.Value);
    Assert.Single(returnTasks);
  }

  [Fact]
  public async Task GetAll_ReturnsOk_WhenListIsEmpty()
  {
    // Arrange
    _serviceMock.Setup(s => s.GetTasksAsync(_projectId))
                .ReturnsAsync(new List<TaskItem>());

    // Act
    var result = await _controller.GetAll(_projectId);

    // Assert
    var okResult = Assert.IsType<OkObjectResult>(result);
    var returnTasks = Assert.IsAssignableFrom<IEnumerable<TaskItem>>(okResult.Value);
    Assert.Empty(returnTasks);
  }

  // ======================================================
  // GET BY ID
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
  // CREATE
  // ======================================================
  [Fact]
  public async Task Create_ReturnsCreated_WhenValid()
  {
    // Arrange
    var inputTask = new TaskItem { Title = "New Task" };
    var createdTask = new TaskItem { Id = Guid.NewGuid(), Title = "New Task" };

    _serviceMock.Setup(s => s.CreateTaskAsync(_projectId, inputTask, _userId))
                .ReturnsAsync(createdTask);

    // Act
    var result = await _controller.Create(_projectId, inputTask);

    // Assert
    var createdResult = Assert.IsType<CreatedAtActionResult>(result);

    if (createdResult.RouteValues?.ContainsKey("projectId") == true)
    {
      Assert.Equal(_projectId, createdResult.RouteValues["projectId"]);
    }

    Assert.True(createdResult.RouteValues?.ContainsKey("id"), "RouteValues does not contain key 'id'");
    Assert.Equal(createdTask.Id, createdResult.RouteValues?["id"]);
  }

  [Fact]
  public async Task Create_ReturnsBadRequest_WhenServiceThrowsArgumentException()
  {
    // Arrange
    var invalidTask = new TaskItem { Title = "" };
    var errorMessage = "Title cannot be empty";

    _serviceMock.Setup(s => s.CreateTaskAsync(_projectId, invalidTask, _userId))
                .ThrowsAsync(new ArgumentException(errorMessage));

    // Act
    var result = await _controller.Create(_projectId, invalidTask);

    // Assert
    var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
    Assert.Equal(errorMessage, badRequestResult.Value);
  }

  // ======================================================
  // CHANGE STATUS
  // ======================================================
  [Fact]
  public async Task ChangeStatus_ReturnsNoContent_WhenSuccess()
  {
    // Arrange
    var taskId = Guid.NewGuid();
    var newStatus = Core.Models.TaskStatus.InProgress;

    _serviceMock.Setup(s => s.ChangeStatusAsync(_projectId, taskId, newStatus, _userId))
                .Returns(Task.CompletedTask);

    // Act
    var result = await _controller.ChangeStatus(_projectId, taskId, newStatus);

    // Assert
    Assert.IsType<NoContentResult>(result);
  }

  [Fact]
  public async Task ChangeStatus_ReturnsNotFound_WhenTaskDoesNotExist()
  {
    // Arrange
    var taskId = Guid.NewGuid();
    var newStatus = Core.Models.TaskStatus.Done;

    _serviceMock.Setup(s => s.ChangeStatusAsync(_projectId, taskId, newStatus, _userId))
                .ThrowsAsync(new KeyNotFoundException());

    // Act
    var result = await _controller.ChangeStatus(_projectId, taskId, newStatus);

    // Assert
    Assert.IsType<NotFoundResult>(result);
  }

  [Fact]
  public async Task ChangeStatus_ThrowsException_WhenServiceThrowsArgumentException()
  {
    // Arrange
    var taskId = Guid.NewGuid();
    var newStatus = Core.Models.TaskStatus.ToDo;

    _serviceMock.Setup(s => s.ChangeStatusAsync(_projectId, taskId, newStatus, _userId))
                .ThrowsAsync(new ArgumentException("Invalid status transition"));

    // Act
    var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
        _controller.ChangeStatus(_projectId, taskId, newStatus));

    //Assert
    Assert.Equal("Invalid status transition", exception.Message);
  }

  // ======================================================
  // DELETE
  // ======================================================
  [Fact]
  public async Task Delete_ReturnsNoContent_WhenSuccess()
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

  [Fact]
  public async Task Delete_ReturnsNotFound_WhenTaskDoesNotExist()
  {
    // Arrange
    var taskId = Guid.NewGuid();

    _serviceMock.Setup(s => s.DeleteTaskAsync(_projectId, taskId, _userId))
                .ThrowsAsync(new KeyNotFoundException());

    // Act
    var result = await _controller.Delete(_projectId, taskId);

    // Assert
    Assert.IsType<NotFoundResult>(result);
  }
}