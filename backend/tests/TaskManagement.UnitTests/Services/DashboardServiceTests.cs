using FluentAssertions;
using Moq;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Enums;

namespace TaskManagement.UnitTests.Services;

public class DashboardServiceTests
{
    private static readonly DateTimeOffset FixedUtcNow = new(2026, 11, 13, 10, 0, 0, TimeSpan.Zero);

    private readonly Mock<ITaskRepository> _taskRepository = new();
    private readonly TestTimeProvider _timeProvider = new(FixedUtcNow);

    private DashboardService CreateSut() => new(_taskRepository.Object, _timeProvider);

    [Fact]
    public async Task GetStatsAsync_ComputesAllStatistics()
    {
        // Arrange
        var workCategoryId = Guid.NewGuid();

        _taskRepository.Setup(x => x.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(42);
        _taskRepository
            .Setup(x => x.GetStatusCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new StatusCount(TaskItemStatus.Todo, 15),
                new StatusCount(TaskItemStatus.InProgress, 10),
                new StatusCount(TaskItemStatus.Completed, 17)
            });
        _taskRepository
            .Setup(x => x.GetPriorityCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new PriorityCount(TaskPriority.Low, 12),
                new PriorityCount(TaskPriority.Medium, 20),
                new PriorityCount(TaskPriority.High, 10)
            });
        _taskRepository
            .Setup(x => x.GetCategoryTaskCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new CategoryTaskCount(workCategoryId, "Kerja", 25),
                new CategoryTaskCount(null, null, 5)
            });
        _taskRepository
            .Setup(x => x.CountOverdueAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(4);
        _taskRepository
            .Setup(x => x.CountDueBetweenAsync(
                FixedUtcNow.UtcDateTime.Date,
                FixedUtcNow.UtcDateTime.Date.AddDays(1),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);
        _taskRepository
            .Setup(x => x.CountDueBetweenAsync(
                FixedUtcNow.UtcDateTime.Date,
                FixedUtcNow.UtcDateTime.Date.AddDays(7),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(8);
        _taskRepository
            .Setup(x => x.GetCompletedCountsAsync(
                FixedUtcNow.UtcDateTime.Date.AddDays(-6),
                FixedUtcNow.UtcDateTime.Date.AddDays(1),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new DailyCompletionCount(FixedUtcNow.UtcDateTime.Date.AddDays(-1), 2),
                new DailyCompletionCount(FixedUtcNow.UtcDateTime.Date.AddDays(-3), 1)
            });

        var sut = CreateSut();

        // Act
        var result = await sut.GetStatsAsync(CancellationToken.None);

        // Assert
        result.TotalTasks.Should().Be(42);
        result.ByStatus.Should().BeEquivalentTo(new { Todo = 15, InProgress = 10, Completed = 17 });
        result.ByPriority.Should().BeEquivalentTo(new { Low = 12, Medium = 20, High = 10 });
        result.OverdueCount.Should().Be(4);
        result.DueTodayCount.Should().Be(3);
        result.DueThisWeekCount.Should().Be(8);
        result.CompletionRate.Should().Be(40.48);

        result.ByCategory.Should().HaveCount(2);
        result.ByCategory[0].CategoryId.Should().Be(workCategoryId);
        result.ByCategory[0].Name.Should().Be("Kerja");
        result.ByCategory[0].Count.Should().Be(25);
        result.ByCategory[1].CategoryId.Should().BeNull();
        result.ByCategory[1].Name.Should().Be("Tanpa Kategori");

        result.CompletedLast7Days.Should().HaveCount(7);
        result.CompletedLast7Days[0].Date.Should().Be("2026-11-07");
        result.CompletedLast7Days[^1].Date.Should().Be("2026-11-13");
        result.CompletedLast7Days.Single(x => x.Date == "2026-11-12").Count.Should().Be(2);
        result.CompletedLast7Days.Single(x => x.Date == "2026-11-10").Count.Should().Be(1);
        result.CompletedLast7Days.Single(x => x.Date == "2026-11-13").Count.Should().Be(0);
    }

    [Fact]
    public async Task GetStatsAsync_WithNoTasks_ReturnsZeroes()
    {
        // Arrange
        _taskRepository.Setup(x => x.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
        _taskRepository
            .Setup(x => x.GetStatusCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<StatusCount>());
        _taskRepository
            .Setup(x => x.GetPriorityCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<PriorityCount>());
        _taskRepository
            .Setup(x => x.GetCategoryTaskCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<CategoryTaskCount>());
        _taskRepository
            .Setup(x => x.GetCompletedCountsAsync(
                It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<DailyCompletionCount>());

        var sut = CreateSut();

        // Act
        var result = await sut.GetStatsAsync(CancellationToken.None);

        // Assert
        result.TotalTasks.Should().Be(0);
        result.CompletionRate.Should().Be(0);
        result.ByStatus.Should().BeEquivalentTo(new { Todo = 0, InProgress = 0, Completed = 0 });
        result.ByPriority.Should().BeEquivalentTo(new { Low = 0, Medium = 0, High = 0 });
        result.ByCategory.Should().BeEmpty();
        result.CompletedLast7Days.Should().HaveCount(7).And.OnlyContain(x => x.Count == 0);
    }

    [Fact]
    public async Task GetStatsAsync_RoundsCompletionRateToTwoDecimals()
    {
        // Arrange
        _taskRepository.Setup(x => x.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(3);
        _taskRepository
            .Setup(x => x.GetStatusCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { new StatusCount(TaskItemStatus.Completed, 1) });
        _taskRepository
            .Setup(x => x.GetPriorityCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<PriorityCount>());
        _taskRepository
            .Setup(x => x.GetCategoryTaskCountsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<CategoryTaskCount>());
        _taskRepository
            .Setup(x => x.GetCompletedCountsAsync(
                It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<DailyCompletionCount>());

        var sut = CreateSut();

        // Act
        var result = await sut.GetStatsAsync(CancellationToken.None);

        // Assert
        result.CompletionRate.Should().Be(33.33);
    }
}
