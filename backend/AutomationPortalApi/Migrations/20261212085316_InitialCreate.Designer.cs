
using System;
using AutomationPortalApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace AutomationPortalApi.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261212085316_InitialCreate")]
    partial class InitialCreate
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "10.0.13");

            modelBuilder.Entity("AutomationPortalApi.Entities.AutomationTool", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("Category")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("TEXT");

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("TEXT");

                    b.Property<bool>("IsActive")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("TEXT");

                    b.Property<int>("SortOrder")
                        .HasColumnType("INTEGER");

                    b.Property<string>("Url")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("AutomationTools", (string)null);

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Category = "Training",
                            Description = "Upload file Excel biaya training lalu direkap per kategori.",
                            IsActive = true,
                            Name = "Upload Biaya Training",
                            SortOrder = 1,
                            Url = "https://example.com/tools/training-cost"
                        },
                        new
                        {
                            Id = 2,
                            Category = "Training",
                            Description = "Menghitung total mandays training per karyawan dari file upload.",
                            IsActive = true,
                            Name = "Rekap Mandays",
                            SortOrder = 2,
                            Url = "https://example.com/tools/mandays"
                        },
                        new
                        {
                            Id = 3,
                            Category = "Dokumen",
                            Description = "Penomoran dan pencatatan dokumen keluar masuk.",
                            IsActive = true,
                            Name = "Register Dokumen",
                            SortOrder = 1,
                            Url = "https://example.com/tools/document-register"
                        },
                        new
                        {
                            Id = 4,
                            Category = "Event",
                            Description = "Check-in peserta acara dengan scan QR code.",
                            IsActive = true,
                            Name = "Scan Boarding Pass",
                            SortOrder = 1,
                            Url = "https://example.com/tools/boarding-pass"
                        },
                        new
                        {
                            Id = 5,
                            Category = "Laporan",
                            Description = "Membuat slide laporan otomatis dari data Excel.",
                            IsActive = false,
                            Name = "Excel ke PPTX",
                            SortOrder = 1,
                            Url = "https://example.com/tools/xlsx-to-pptx"
                        });
                });

            modelBuilder.Entity("AutomationPortalApi.Entities.ToolAccess", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("GrantedAt")
                        .HasColumnType("TEXT");

                    b.Property<int>("ToolId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("UserId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("UserId");

                    b.HasIndex("ToolId", "UserId")
                        .IsUnique();

                    b.ToTable("ToolAccesses");
                });

            modelBuilder.Entity("AutomationPortalApi.Entities.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("TEXT");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("TEXT");

                    b.Property<string>("Username")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("TEXT")
                        .UseCollation("NOCASE");

                    b.HasKey("Id");

                    b.HasIndex("Username")
                        .IsUnique();

                    b.ToTable("Users");
                });

            modelBuilder.Entity("AutomationPortalApi.Entities.ToolAccess", b =>
                {
                    b.HasOne("AutomationPortalApi.Entities.AutomationTool", "Tool")
                        .WithMany("Accesses")
                        .HasForeignKey("ToolId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("AutomationPortalApi.Entities.User", "User")
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Tool");

                    b.Navigation("User");
                });

            modelBuilder.Entity("AutomationPortalApi.Entities.AutomationTool", b =>
                {
                    b.Navigation("Accesses");
                });
#pragma warning restore 612, 618
        }
    }
}
