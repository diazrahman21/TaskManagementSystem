using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using TaskManagement.Application.DTOs.Categories;
using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.IntegrationTests;

public class TasksEndpointTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static HttpClient CreateClient(CustomWebApplicationFactory factory) => factory.CreateClient();

    private static async Task<TaskDto> CreateTaskAsync(
        HttpClient client,
        string title,
        string priority = "Medium",
        DateTime? dueDate = null,
        Guid? categoryId = null)
    {
        var response = await client.PostAsJsonAsync("/api/tasks", new
        {
            title,
            description = "Dibuat oleh integration test",
            priority,
            dueDate,
            categoryId
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var task = await response.Content.ReadFromJsonAsync<TaskDto>(JsonOptions);
        task.Should().NotBeNull();
        return task!;
    }

    [Fact]
    public async Task Post_ValidTask_ReturnsCreatedWithLocation()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);

        var response = await client.PostAsJsonAsync("/api/tasks", new
        {
            title = "Siapkan laporan bulanan",
            description = "Rekap progres semua project",
            priority = "High",
            dueDate = DateTime.UtcNow.Date.AddDays(2)
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var created = await response.Content.ReadFromJsonAsync<TaskDto>(JsonOptions);
        created!.Title.Should().Be("Siapkan laporan bulanan");
        created.Status.Should().Be(Domain.Enums.TaskItemStatus.Todo);
        created.Priority.Should().Be(Domain.Enums.TaskPriority.High);
        created.IsOverdue.Should().BeFalse();

        var fetched = await client.GetFromJsonAsync<TaskDto>(
            $"/api/tasks/{created.Id}", JsonOptions);
        fetched!.Id.Should().Be(created.Id);
    }

    [Fact]
    public async Task Post_ShortTitle_ReturnsValidationError()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);

        var response = await client.PostAsJsonAsync("/api/tasks", new { title = "ab" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("errors")
            .GetProperty("title")[0].GetString()
            .Should().Contain("3-200");
    }

    [Fact]
    public async Task Post_PastDueDate_ReturnsValidationError()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);

        var response = await client.PostAsJsonAsync("/api/tasks", new
        {
            title = "Tugas dengan tanggal lampau",
            dueDate = DateTime.UtcNow.Date.AddDays(-1)
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("errors")
            .GetProperty("dueDate")[0].GetString()
            .Should().Contain("masa lalu");
    }

    [Fact]
    public async Task Get_SupportsSearchFilterSortAndPagination()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);

        await CreateTaskAsync(client, "Alpha task", "High");
        await CreateTaskAsync(client, "Beta task", "Low");
        await CreateTaskAsync(client, "Gamma task", "Medium");

        await client.PatchAsJsonAsync(
            $"/api/tasks/{(await CreateTaskAsync(client, "Delta task")).Id}/status",
            new { status = "InProgress" });

        var firstPage = await client.GetFromJsonAsync<PagedTaskResponse>(
            "/api/tasks?page=1&pageSize=2&sortBy=title&sortDir=asc", JsonOptions);

        firstPage!.TotalCount.Should().Be(4);
        firstPage.Page.Should().Be(1);
        firstPage.PageSize.Should().Be(2);
        firstPage.TotalPages.Should().Be(2);
        firstPage.HasNext.Should().BeTrue();
        firstPage.HasPrevious.Should().BeFalse();
        firstPage.Items.Select(x => x.Title).Should().ContainInOrder("Alpha task", "Beta task");

        var search = await client.GetFromJsonAsync<PagedTaskResponse>(
            "/api/tasks?search=gamma", JsonOptions);
        search!.TotalCount.Should().Be(1);
        search.Items[0].Title.Should().Be("Gamma task");

        var byPriority = await client.GetFromJsonAsync<PagedTaskResponse>(
            "/api/tasks?priority=High", JsonOptions);
        byPriority!.Items.Should().ContainSingle(x => x.Title == "Alpha task");

        var byStatus = await client.GetFromJsonAsync<PagedTaskResponse>(
            "/api/tasks?status=InProgress", JsonOptions);
        byStatus!.Items.Should().ContainSingle(x => x.Title == "Delta task");
    }

    [Fact]
    public async Task PatchStatus_SetsAndClearsCompletedAt()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);
        var task = await CreateTaskAsync(client, "Tugas untuk diselesaikan");

        var completedResponse = await client.PatchAsJsonAsync(
            $"/api/tasks/{task.Id}/status", new { status = "Completed" });
        completedResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var completed = await completedResponse.Content.ReadFromJsonAsync<TaskDto>(JsonOptions);
        completed!.Status.Should().Be(Domain.Enums.TaskItemStatus.Completed);
        completed.CompletedAt.Should().NotBeNull();

        var reopenedResponse = await client.PatchAsJsonAsync(
            $"/api/tasks/{task.Id}/status", new { status = "Todo" });
        var reopened = await reopenedResponse.Content.ReadFromJsonAsync<TaskDto>(JsonOptions);
        reopened!.Status.Should().Be(Domain.Enums.TaskItemStatus.Todo);
        reopened.CompletedAt.Should().BeNull();
    }

    [Fact]
    public async Task PatchStatus_UnknownStatus_ReturnsBadRequest()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);
        var task = await CreateTaskAsync(client, "Tugas status invalid");

        var response = await client.PatchAsJsonAsync(
            $"/api/tasks/{task.Id}/status", new { status = "Done" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Put_UpdatesTaskAndAllowsOverdueDueDate()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);
        var task = await CreateTaskAsync(client, "Tugas overdue");

        var response = await client.PutAsJsonAsync($"/api/tasks/{task.Id}", new
        {
            title = "Tugas overdue diperbarui",
            description = (string?)null,
            priority = "Low",
            dueDate = DateTime.UtcNow.Date.AddDays(-1),
            status = "Todo"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await response.Content.ReadFromJsonAsync<TaskDto>(JsonOptions);
        updated!.Title.Should().Be("Tugas overdue diperbarui");
        updated.Priority.Should().Be(Domain.Enums.TaskPriority.Low);
        updated.IsOverdue.Should().BeTrue();
    }

    [Fact]
    public async Task Put_UpdatesTaskWithExistingCategory()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);

        var categoryResponse = await client.PostAsJsonAsync(
            "/api/categories", new { name = "Kategori untuk update", color = "#3B82F6" });
        categoryResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var category = await categoryResponse.Content.ReadFromJsonAsync<CategoryDto>(JsonOptions);
        category.Should().NotBeNull();

        var task = await CreateTaskAsync(
            client, "Tugas dengan kategori", categoryId: category!.Id);

        var response = await client.PutAsJsonAsync($"/api/tasks/{task.Id}", new
        {
            title = "Tugas dengan kategori diperbarui",
            description = "Kategori tetap terhubung",
            priority = "High",
            categoryId = category.Id,
            status = "InProgress"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<TaskDto>(JsonOptions);
        updated!.Title.Should().Be("Tugas dengan kategori diperbarui");
        updated.Status.Should().Be(Domain.Enums.TaskItemStatus.InProgress);
        updated.Category!.Id.Should().Be(category.Id);
    }

    [Fact]
    public async Task Delete_ThenGet_ReturnsNotFound()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);
        var task = await CreateTaskAsync(client, "Tugas yang akan dihapus");

        var deleteResponse = await client.DeleteAsync($"/api/tasks/{task.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await client.GetAsync($"/api/tasks/{task.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);

        var response = await client.GetAsync($"/api/tasks/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_InvalidSortBy_ReturnsValidationError()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);

        var response = await client.GetAsync("/api/tasks?sortBy=nama");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("errors")
            .GetProperty("sortBy")[0].GetString()
            .Should().Contain("tidak valid");
    }

    [Fact]
    public async Task Get_PageSizeTooLarge_ReturnsValidationError()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = CreateClient(factory);

        var response = await client.GetAsync("/api/tasks?pageSize=500");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    private sealed class PagedTaskResponse
    {
        public List<TaskDto> Items { get; init; } = new();
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int TotalPages { get; init; }
        public bool HasNext { get; init; }
        public bool HasPrevious { get; init; }
    }
}
