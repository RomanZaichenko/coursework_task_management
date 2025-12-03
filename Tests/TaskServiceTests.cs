using Core.Interfaces;
using Core.Models;
using Core.Services;
using Moq;
using Xunit;

public class TaskServiceTests
{
  private readonly Mock<ITaskRepository> _repoMock;
  private readonly TaskService _service;

  public TaskServiceTests()
  {
    _repoMock = new Mock<ITaskRepository>();
    _service = new TaskService(_repoMock.Object);
  }

  // ======================================================
  // GET ALL
  // ======================================================
  [Fact]
  public async Task GetAllAsync_ReturnsList()
  {
    // Arrange
    // Використовуємо Guid.NewGuid() для створення реального ID
    var expectedId = Guid.NewGuid();
    var expectedTasks = new List<TaskItem>
        {
            new TaskItem { Id = expectedId, Title = "Test" }
        };

    _repoMock.Setup(r => r.GetAllAsync())
             .ReturnsAsync(expectedTasks);

    // Act
    var result = await _service.GetAllAsync();

    // Assert
    Assert.Single(result);
    // Порівнюємо Guid коректно
    Assert.Equal(expectedId, result.First().Id);
  }

  [Fact]
  public async Task GetAllAsync_ReturnsEmptyList()
  {
    // Arrange
    _repoMock.Setup(r => r.GetAllAsync())
             .ReturnsAsync(new List<TaskItem>());

    // Act
    var result = await _service.GetAllAsync();

    // Assert
    Assert.Empty(result);
  }

  // ======================================================
  // GET BY ID
  // ======================================================
  [Fact]
  public async Task GetByIdAsync_ReturnsTask()
  {
    // Arrange
    var taskId = Guid.NewGuid();
    var expectedTask = new TaskItem { Id = taskId, Title = "Test" };

    _repoMock.Setup(r => r.GetByIdAsync(taskId))
             .ReturnsAsync(expectedTask);

    // Act
    var result = await _service.GetByIdAsync(taskId);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(taskId, result.Id);
  }

  [Fact]
  public async Task GetByIdAsync_Throws_WhenNotFound()
  {
    // Arrange
    var taskId = Guid.NewGuid();

    _repoMock.Setup(r => r.GetByIdAsync(taskId))
             .ReturnsAsync((TaskItem?)null);

    // Act
    Func<Task> act = async () => await _service.GetByIdAsync(taskId);

    // Assert
    await Assert.ThrowsAsync<KeyNotFoundException>(act);
  }

  // ======================================================
  // CREATE
  // ======================================================
  [Fact]
  public async Task CreateAsync_Success()
  {
    // Arrange
    var newTaskInput = new TaskItem { Title = "New" };

    // Симулюємо, що база даних присвоїла новий GUID
    var expectedId = Guid.NewGuid();
    var createdTask = new TaskItem { Id = expectedId, Title = "New" };

    _repoMock.Setup(r => r.CreateAsync(newTaskInput))
             .ReturnsAsync(createdTask);

    // Act
    var result = await _service.CreateAsync(newTaskInput);

    // Assert
    // Перевіряємо, що ID не пустий і відповідає тому, що повернув репозиторій
    Assert.NotEqual(Guid.Empty, result.Id);
    Assert.Equal(expectedId, result.Id);
    Assert.Equal("New", result.Title);
  }

  [Fact]
  public async Task CreateAsync_Throws_WhenTitleMissing()
  {
    // Arrange
    var newTask = new TaskItem { Title = "" };

    // Act
    Func<Task> act = async () => await _service.CreateAsync(newTask);

    // Assert
    await Assert.ThrowsAsync<ArgumentException>(act);
  }

  [Fact]
  public async Task CreateAsync_Throws_WhenRepositoryFails()
  {
    // Arrange
    var newTask = new TaskItem { Title = "Valid" };

    _repoMock.Setup(r => r.CreateAsync(newTask))
             .ThrowsAsync(new Exception("DB error"));

    // Act
    Func<Task> act = async () => await _service.CreateAsync(newTask);

    // Assert
    await Assert.ThrowsAsync<Exception>(act);
  }

  // ======================================================
  // UPDATE
  // ======================================================
  [Fact]
  public async Task UpdateAsync_Success()
  {
    // Arrange
    var taskId = Guid.NewGuid();
    var task = new TaskItem { Id = taskId, Title = "Updated" };

    _repoMock.Setup(r => r.UpdateAsync(task))
             .ReturnsAsync(true);

    // Act
    await _service.UpdateAsync(task);

    // Assert
    _repoMock.Verify(r => r.UpdateAsync(task), Times.Once);
  }

  [Fact]
  public async Task UpdateAsync_Throws_WhenNotFound()
  {
    // Arrange
    var taskId = Guid.NewGuid();
    var task = new TaskItem { Id = taskId, Title = "Updated" };

    _repoMock.Setup(r => r.UpdateAsync(task))
             .ReturnsAsync(false);

    // Act
    Func<Task> act = async () => await _service.UpdateAsync(task);

    // Assert
    await Assert.ThrowsAsync<KeyNotFoundException>(act);
  }

  [Fact]
  public async Task UpdateAsync_Throws_WhenRepositoryFails()
  {
    // Arrange
    var task = new TaskItem { Id = Guid.NewGuid(), Title = "Updated" };

    _repoMock.Setup(r => r.UpdateAsync(task))
             .ThrowsAsync(new Exception("DB fail"));

    // Act
    Func<Task> act = async () => await _service.UpdateAsync(task);

    // Assert
    await Assert.ThrowsAsync<Exception>(act);
  }

  // ======================================================
  // DELETE
  // ======================================================
  [Fact]
  public async Task DeleteAsync_Success()
  {
    // Arrange
    var taskId = Guid.NewGuid();

    _repoMock.Setup(r => r.DeleteAsync(taskId))
             .ReturnsAsync(true);

    // Act
    await _service.DeleteAsync(taskId);

    // Assert
    _repoMock.Verify(r => r.DeleteAsync(taskId), Times.Once);
  }

  [Fact]
  public async Task DeleteAsync_Throws_WhenNotFound()
  {
    // Arrange
    var taskId = Guid.NewGuid();

    _repoMock.Setup(r => r.DeleteAsync(taskId))
             .ReturnsAsync(false);

    // Act
    Func<Task> act = async () => await _service.DeleteAsync(taskId);

    // Assert
    await Assert.ThrowsAsync<KeyNotFoundException>(act);
  }

  [Fact]
  public async Task DeleteAsync_Throws_WhenRepositoryFails()
  {
    // Arrange
    var taskId = Guid.NewGuid();

    _repoMock.Setup(r => r.DeleteAsync(taskId))
             .ThrowsAsync(new Exception("DB error"));

    // Act
    Func<Task> act = async () => await _service.DeleteAsync(taskId);

    // Assert
    await Assert.ThrowsAsync<Exception>(act);
  }
}