using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using TaskManagement.Application.DTOs.Categories;

namespace TaskManagement.IntegrationTests;

public class CategoriesEndpointTests
{
    private static async Task<CategoryDto> CreateCategoryAsync(
        HttpClient client,
        string name,
        string? color = "#3B82F6")
    {
        var response = await client.PostAsJsonAsync("/api/categories", new { name, color });
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var category = await response.Content.ReadFromJsonAsync<CategoryDto>();
        category.Should().NotBeNull();
        return category!;
    }

    [Fact]
    public async Task CrudFlow_Works()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var created = await CreateCategoryAsync(client, "Kantor");
        created.Name.Should().Be("Kantor");
        created.Color.Should().Be("#3B82F6");
        created.TaskCount.Should().Be(0);

        var list = await client.GetFromJsonAsync<List<CategoryDto>>("/api/categories");
        list!.Should().Contain(c => c.Id == created.Id && c.Name == "Kantor");

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/categories/{created.Id}",
            new { name = "Kantor Pusat", color = "#10B981" });
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updated = await updateResponse.Content.ReadFromJsonAsync<CategoryDto>();
        updated!.Name.Should().Be("Kantor Pusat");
        updated.Color.Should().Be("#10B981");

        var deleteResponse = await client.DeleteAsync($"/api/categories/{created.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await client.GetAsync($"/api/categories/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_DuplicateNameDifferentCase_ReturnsConflict()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        await CreateCategoryAsync(client, "Pekerjaan");

        var response = await client.PostAsJsonAsync(
            "/api/categories", new { name = "pekerjaan", color = (string?)null });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Delete_CategoryUsedByTask_ReturnsConflict()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();
        var category = await CreateCategoryAsync(client, "Sedang Dipakai");

        var taskResponse = await client.PostAsJsonAsync("/api/tasks", new
        {
            title = "Tugas dalam kategori",
            categoryId = category.Id
        });
        taskResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var response = await client.DeleteAsync($"/api/categories/{category.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Create_InvalidColor_ReturnsValidationError()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/categories", new { name = "Warna Salah", color = "biru" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("errors")
            .GetProperty("color")[0].GetString()
            .Should().Contain("hex");
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        using var factory = new CustomWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/categories/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
