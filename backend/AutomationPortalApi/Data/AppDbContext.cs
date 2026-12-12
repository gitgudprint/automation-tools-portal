using AutomationPortalApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AutomationPortalApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<AutomationTool> Tools => Set<AutomationTool>();
    public DbSet<ToolAccess> ToolAccesses => Set<ToolAccess>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var utc = new ValueConverter<DateTime, DateTime>(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username).HasMaxLength(30).UseCollation("NOCASE");
            entity.Property(u => u.CreatedAt).HasConversion(utc);
            entity.Property(u => u.Role).HasMaxLength(20);
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<AutomationTool>(entity =>
        {
            entity.ToTable("AutomationTools");
            entity.Property(t => t.Name).HasMaxLength(100);
            entity.Property(t => t.Description).HasMaxLength(500);
            entity.Property(t => t.Category).HasMaxLength(50);
            entity.Property(t => t.Url).HasMaxLength(255);

            entity.HasData(
                new AutomationTool { Id = 1, Name = "Upload Biaya Training", Description = "Upload file Excel biaya training lalu direkap per kategori.", Category = "Training", Url = "https://example.com/tools/training-cost", SortOrder = 1 },
                new AutomationTool { Id = 2, Name = "Rekap Mandays", Description = "Menghitung total mandays training per karyawan dari file upload.", Category = "Training", Url = "https://example.com/tools/mandays", SortOrder = 2 },
                new AutomationTool { Id = 3, Name = "Register Dokumen", Description = "Penomoran dan pencatatan dokumen keluar masuk.", Category = "Dokumen", Url = "https://example.com/tools/document-register", SortOrder = 1 },
                new AutomationTool { Id = 4, Name = "Scan Boarding Pass", Description = "Check-in peserta acara dengan scan QR code.", Category = "Event", Url = "https://example.com/tools/boarding-pass", SortOrder = 1 },
                new AutomationTool { Id = 5, Name = "Excel ke PPTX", Description = "Membuat slide laporan otomatis dari data Excel.", Category = "Laporan", Url = "https://example.com/tools/xlsx-to-pptx", SortOrder = 1, IsActive = false }
            );
        });

        modelBuilder.Entity<ToolAccess>(entity =>
        {
            entity.Property(a => a.GrantedAt).HasConversion(utc);
            entity.HasIndex(a => new { a.ToolId, a.UserId }).IsUnique();
            entity.HasOne(a => a.Tool).WithMany(t => t.Accesses).HasForeignKey(a => a.ToolId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(a => a.User).WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
