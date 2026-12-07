using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace TaskManagement.IntegrationTests;

/// <summary>
/// WebApplicationFactory yang memakai database InMemory dan tidak menjalankan seeding
/// sehingga setiap factory memiliki data yang terisolasi.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"TaskManagementTests_{Guid.NewGuid():N}";

    static CustomWebApplicationFactory()
    {
        // Environment variable dipakai agar konfigurasi sudah terbaca sejak Program.cs
        // dijalankan, termasuk saat memutuskan apakah seeding dijalankan.
        Environment.SetEnvironmentVariable("Database__Provider", "InMemory");
        Environment.SetEnvironmentVariable("Seed__Enabled", "false");
        Environment.SetEnvironmentVariable("HttpsRedirection__Enabled", "false");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Database:Provider", "InMemory");
        builder.UseSetting("Database:InMemoryName", _databaseName);
        builder.UseSetting("Seed:Enabled", "false");
        builder.UseSetting("HttpsRedirection:Enabled", "false");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:Provider"] = "InMemory",
                ["Database:InMemoryName"] = _databaseName,
                ["Seed:Enabled"] = "false",
                ["HttpsRedirection:Enabled"] = "false"
            });
        });
    }
}
