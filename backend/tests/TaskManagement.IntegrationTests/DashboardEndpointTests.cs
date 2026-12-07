using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using TaskManagement.Application.Common.Models;
using TaskManagement.Application.DTOs.Dashboard;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.IntegrationTests;

public class DashboardEndpointTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static async Task<TaskDto> CreateTaskAsync(
        HttpClient client,
        string title,
        string priority = "Medium",
        DateTime? dueDate = null)
    {
        var response = await client.PostAsJsonAsync("/api/tasks", new
        {
            title,
            priority,
            dueDate
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await response.Content.ReadFromJsonAsync<TaskDto>(JsonOptions))!;
    }

    [Fact]
    public async Task GetStats_ReflectsTasksInDatabase()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var dueToday = await CreateTaskAsync(
            client, "Tugas hari ini", "High", DateTime.UtcNow.Date);
        var completedTask = await CreateTaskAsync(client, "Tugas selesai", "Low");
        var overdueCandidate = await CreateTaskAsync(client, "Tugas terlambat", "Medium");

        await client.PatchAsJsonAsync(
            $"/api/tasks/{completedTask.Id}/status", new { status = "Completed" });

        var overdueResponse = await client.PutAsJsonAsync(
            $"/api/tasks/{overdueCandidate.Id}",
            new
            {
                title = "Tugas terlambat",
                priority = "Medium",
                dueDate = DateTime.UtcNow.Date.AddDays(-1),
                status = "Todo"
            });
        overdueResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var stats = await client.GetFromJsonAsync<DashboardStatsDto>(
            "/api/dashboard/stats", JsonOptions);

        stats.Should().NotBeNull();
        stats!.TotalTasks.Should().Be(3);
        stats.ByStatus.Todo.Should().Be(2);
        stats.ByStatus.Completed.Should().Be(1);
        stats.ByStatus.InProgress.Should().Be(0);
        stats.ByPriority.High.Should().Be(1);
        stats.ByPriority.Low.Should().Be(1);
        stats.ByPriority.Medium.Should().Be(1);
        stats.OverdueCount.Should().Be(1);
        stats.DueTodayCount.Should().Be(1);
        stats.DueThisWeekCount.Should().Be(1);
        stats.CompletionRate.Should().Be(33.33);

        stats.ByCategory.Should().ContainSingle();
        stats.ByCategory[0].CategoryId.Should().BeNull();
        stats.ByCategory[0].Name.Should().Be("Tanpa Kategori");
        stats.ByCategory[0].Count.Should().Be(3);

        stats.CompletedLast7Days.Should().HaveCount(7);
        stats.CompletedLast7Days[^1].Date.Should().Be(DateTime.UtcNow.ToString("yyyy-MM-dd"));
        stats.CompletedLast7Days[^1].Count.Should().Be(1);

        dueToday.IsOverdue.Should().BeFalse();

        var overdueTasks = await client.GetFromJsonAsync<PagedResult<TaskDto>>(
            "/api/tasks?overdueOnly=true", JsonOptions);
        overdueTasks!.Items.Select(task => task.Id)
            .Should()
            .BeEquivalentTo(new[] { overdueCandidate.Id });
    }
}
