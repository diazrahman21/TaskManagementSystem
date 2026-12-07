using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Infrastructure.Persistence.Seed;

/// <summary>
/// Mengisi database dengan kategori dan tugas contoh saat pertama kali dijalankan.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbSeeder));

        if (db.Database.IsRelational())
        {
            await db.Database.MigrateAsync(cancellationToken);
        }

        if (await db.Categories.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Database sudah berisi data, seeding dilewati.");
            return;
        }

        var today = DateTime.UtcNow.Date;
        var now = DateTime.UtcNow;

        var work = new Category { Name = "Kerja", Color = "#3B82F6", CreatedAt = now };
        var personal = new Category { Name = "Pribadi", Color = "#10B981", CreatedAt = now };
        var learning = new Category { Name = "Belajar", Color = "#F59E0B", CreatedAt = now };

        await db.Categories.AddRangeAsync(new[] { work, personal, learning }, cancellationToken);

        var tasks = new List<TaskItem>
        {
            new()
            {
                Title = "Siapkan laporan bulanan",
                Description = "Rekap progres semua project untuk presentasi manajemen.",
                Status = TaskItemStatus.InProgress,
                Priority = TaskPriority.High,
                DueDate = today.AddDays(3),
                Category = work,
                CreatedAt = now.AddDays(-2)
            },
            new()
            {
                Title = "Review pull request tim backend",
                Description = "Periksa PR modul autentikasi dan endpoint laporan.",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.Medium,
                DueDate = today.AddDays(1),
                Category = work,
                CreatedAt = now.AddDays(-1)
            },
            new()
            {
                Title = "Rapat koordinasi sprint",
                Description = "Sinkronisasi progres dan blocker bersama tim produk.",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.Low,
                DueDate = today,
                Category = work,
                CreatedAt = now.AddHours(-8)
            },
            new()
            {
                Title = "Perbaiki bug halaman login",
                Status = TaskItemStatus.InProgress,
                Priority = TaskPriority.High,
                DueDate = today.AddDays(-2),
                Category = work,
                CreatedAt = now.AddDays(-5)
            },
            new()
            {
                Title = "Belanja kebutuhan dapur",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.Medium,
                DueDate = today,
                Category = personal,
                CreatedAt = now.AddDays(-3)
            },
            new()
            {
                Title = "Olahraga pagi",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.Low,
                DueDate = today.AddDays(-1),
                CompletedAt = now.AddDays(-1),
                Category = personal,
                CreatedAt = now.AddDays(-4)
            },
            new()
            {
                Title = "Baca buku Clean Architecture",
                Description = "Lanjutkan bab tentang dependency inversion.",
                Status = TaskItemStatus.InProgress,
                Priority = TaskPriority.Medium,
                DueDate = today.AddDays(7),
                Category = learning,
                CreatedAt = now.AddDays(-6)
            },
            new()
            {
                Title = "Selesaikan kursus EF Core",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.Medium,
                DueDate = today.AddDays(-3),
                CompletedAt = now.AddDays(-2),
                Category = learning,
                CreatedAt = now.AddDays(-9)
            },
            new()
            {
                Title = "Update dokumentasi API",
                Description = "Tambahkan contoh request/response untuk endpoint dashboard.",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.Medium,
                DueDate = today.AddDays(5),
                Category = work,
                CreatedAt = now.AddDays(-2)
            },
            new()
            {
                Title = "Bayar tagihan listrik",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.High,
                DueDate = today.AddDays(-1),
                Category = personal,
                CreatedAt = now.AddDays(-7)
            },
            new()
            {
                Title = "Backup database produksi",
                Status = TaskItemStatus.Completed,
                Priority = TaskPriority.High,
                DueDate = today.AddDays(-4),
                CompletedAt = now.AddDays(-4),
                Category = work,
                CreatedAt = now.AddDays(-8)
            },
            new()
            {
                Title = "Rencana liburan akhir tahun",
                Description = "Bandingkan pilihan destinasi dan anggaran.",
                Status = TaskItemStatus.Todo,
                Priority = TaskPriority.Low,
                CreatedAt = now.AddDays(-1)
            }
        };

        await db.Tasks.AddRangeAsync(tasks, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeding selesai: {Categories} kategori dan {Tasks} tugas ditambahkan.",
            db.Categories.Count(), db.Tasks.Count());
    }
}
