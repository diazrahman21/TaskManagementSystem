using FluentAssertions;
using Moq;
using TaskManagement.Application.Common.Exceptions;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.UnitTests.Services;

public class TaskServiceTests
{
    private static readonly DateTimeOffset FixedUtcNow = new(2026, 11, 13, 9, 0, 0, TimeSpan.Zero);
    private static readonly Guid TaskId = Guid.Parse("3f2b1c6e-8a4d-4c1f-9d2e-1a2b3c4d5e6f");

    private readonly Mock<ITaskRepository> _taskRepository = new();
    private readonly Mock<ICategoryRepository> _categoryRepository = new();
    private readonly TestTimeProvider _timeProvider = new(FixedUtcNow);

    public TaskServiceTests()
    {
        _taskRepository
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    private TaskService CreateSut() =>
        new(_taskRepository.Object, _categoryRepository.Object, _timeProvider);

    private static TaskItem CreateTask(
        TaskItemStatus status = TaskItemStatus.Todo,
        DateTime? completedAt = null,
        Guid? categoryId = null) =>
        new()
        {
            Id = TaskId,
            Title = "Tugas contoh",
            Description = "Deskripsi contoh",
            Status = status,
            Priority = TaskPriority.Medium,
            CompletedAt = completedAt,
            CategoryId = categoryId,
            CreatedAt = FixedUtcNow.UtcDateTime.AddDays(-2)
        };

    private void SetupExistingTask(TaskItem task)
    {
        _taskRepository
            .Setup(x => x.GetByIdAsync(TaskId, It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenCompleted_SetsCompletedAt()
    {
        // Arrange
        var task = CreateTask();
        SetupExistingTask(task);
        var sut = CreateSut();

        // Act
        var result = await sut.UpdateStatusAsync(
            TaskId,
            new UpdateTaskStatusRequest { Status = TaskItemStatus.Completed },
            CancellationToken.None);

        // Assert
        task.Status.Should().Be(TaskItemStatus.Completed);
        task.CompletedAt.Should().Be(FixedUtcNow.UtcDateTime);
        result.CompletedAt.Should().Be(FixedUtcNow.UtcDateTime);
        result.Status.Should().Be(TaskItemStatus.Completed);
        _taskRepository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenReopened_ClearsCompletedAt()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Completed, FixedUtcNow.UtcDateTime.AddDays(-1));
        SetupExistingTask(task);
        var sut = CreateSut();

        // Act
        var result = await sut.UpdateStatusAsync(
            TaskId,
            new UpdateTaskStatusRequest { Status = TaskItemStatus.InProgress },
            CancellationToken.None);

        // Assert
        task.Status.Should().Be(TaskItemStatus.InProgress);
        task.CompletedAt.Should().BeNull();
        result.CompletedAt.Should().BeNull();
    }

    [Fact]
    public async Task UpdateStatusAsync_WithSameStatus_DoesNotPersist()
    {
        // Arrange
        var task = CreateTask(TaskItemStatus.Completed, FixedUtcNow.UtcDateTime.AddDays(-2));
        SetupExistingTask(task);
        var sut = CreateSut();

        // Act
        await sut.UpdateStatusAsync(
            TaskId,
            new UpdateTaskStatusRequest { Status = TaskItemStatus.Completed },
            CancellationToken.None);

        // Assert
        task.CompletedAt.Should().Be(FixedUtcNow.UtcDateTime.AddDays(-2));
        _taskRepository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithCompletedStatus_SetsCompletedAt()
    {
        // Arrange
        var task = CreateTask();
        SetupExistingTask(task);
        var sut = CreateSut();

        // Act
        var result = await sut.UpdateAsync(
            TaskId,
            new UpdateTaskRequest
            {
                Title = "  Judul diperbarui  ",
                Priority = TaskPriority.High,
                Status = TaskItemStatus.Completed
            },
            CancellationToken.None);

        // Assert
        result.Title.Should().Be("Judul diperbarui");
        result.Priority.Should().Be(TaskPriority.High);
        task.CompletedAt.Should().Be(FixedUtcNow.UtcDateTime);
        _taskRepository.Verify(x => x.Update(task), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_TrimsTitleAndUsesDefaults()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var result = await sut.CreateAsync(
            new CreateTaskRequest
            {
                Title = "  Tugas baru  ",
                Description = "   ",
                Priority = TaskPriority.High
            },
            CancellationToken.None);

        // Assert
        result.Title.Should().Be("Tugas baru");
        result.Description.Should().BeNull();
        result.Status.Should().Be(TaskItemStatus.Todo);
        result.Priority.Should().Be(TaskPriority.High);
        result.Category.Should().BeNull();
        result.CreatedAt.Should().Be(FixedUtcNow.UtcDateTime);
        _taskRepository.Verify(x => x.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Once);
        _taskRepository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithCategory_SetsCategory()
    {
        // Arrange
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Kerja",
            Color = "#3B82F6",
            CreatedAt = FixedUtcNow.UtcDateTime.AddDays(-10)
        };

        _categoryRepository
            .Setup(x => x.GetByIdAsync(category.Id, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(category);

        var sut = CreateSut();

        // Act
        var result = await sut.CreateAsync(
            new CreateTaskRequest { Title = "Tugas berkategori", CategoryId = category.Id },
            CancellationToken.None);

        // Assert
        result.Category.Should().NotBeNull();
        result.Category!.Name.Should().Be("Kerja");
        result.Category.Color.Should().Be("#3B82F6");
    }

    [Fact]
    public async Task CreateAsync_WithUnknownCategory_ThrowsValidationException()
    {
        // Arrange
        var categoryId = Guid.NewGuid();
        _categoryRepository
            .Setup(x => x.GetByIdAsync(categoryId, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);

        var sut = CreateSut();

        // Act
        var act = () => sut.CreateAsync(
            new CreateTaskRequest { Title = "Tugas tanpa kategori valid", CategoryId = categoryId },
            CancellationToken.None);

        // Assert
        (await act.Should().ThrowAsync<ValidationException>())
            .Which.Errors.Should().ContainKey("categoryId");
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ThrowsNotFoundException()
    {
        // Arrange
        var sut = CreateSut();

        // Act
        var act = () => sut.GetByIdAsync(TaskId, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_RemovesTaskAndSaves()
    {
        // Arrange
        var task = CreateTask();
        SetupExistingTask(task);
        var sut = CreateSut();

        // Act
        await sut.DeleteAsync(TaskId, CancellationToken.None);

        // Assert
        _taskRepository.Verify(x => x.Delete(task), Times.Once);
        _taskRepository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetPagedAsync_MapsOverdueFlag()
    {
        // Arrange
        var overdue = CreateTask();
        overdue.DueDate = FixedUtcNow.UtcDateTime.AddDays(-1);

        var page = new PagedResult<TaskItem>(
            new[] { overdue }, 1, 10, 1);

        _taskRepository
            .Setup(x => x.GetPagedAsync(It.IsAny<TaskQueryParameters>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(page);

        var sut = CreateSut();

        // Act
        var result = await sut.GetPagedAsync(new TaskQueryParameters(), CancellationToken.None);

        // Assert
        result.Items.Should().ContainSingle();
        result.Items[0].IsOverdue.Should().BeTrue();
        result.TotalPages.Should().Be(1);
    }
}
