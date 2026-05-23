using ComputersManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputersManager.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Pc> PCs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PcComponent> PCComponents { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pc>(entity =>
        {
            entity.ToTable("PCs");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<ComponentType>(entity =>
        {
            entity.ToTable("ComponentTypes");
            entity.HasKey(ct => ct.Id);
            entity.Property(ct => ct.Abbreviation).HasMaxLength(30).IsRequired();
            entity.Property(ct => ct.Name).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<ComponentManufacturer>(entity =>
        {
            entity.ToTable("ComponentManufacturers");
            entity.HasKey(cm => cm.Id);
            entity.Property(cm => cm.Abbreviation).HasMaxLength(30).IsRequired();
            entity.Property(cm => cm.FullName).HasMaxLength(300).IsRequired();
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity.ToTable("Components");
            entity.HasKey(c => c.Code);
            entity.Property(c => c.Code).HasMaxLength(10).IsRequired();
            entity.Property(c => c.Name).HasMaxLength(300).IsRequired();
            entity.Property(c => c.Description).IsRequired();

            entity.HasOne(c => c.Manufacturer)
                .WithMany(m => m.Components)
                .HasForeignKey(c => c.ComponentManufacturersId)
                .HasConstraintName("Components_ComponentManufacturers");

            entity.HasOne(c => c.Type)
                .WithMany(t => t.Components)
                .HasForeignKey(c => c.ComponentTypesId)
                .HasConstraintName("Components_ComponentTypes");
        });

        modelBuilder.Entity<PcComponent>(entity =>
        {
            entity.ToTable("PCComponents");
            entity.HasKey(pc => new { pc.PCId, pc.ComponentCode });
            entity.Property(pc => pc.ComponentCode).HasMaxLength(10).IsRequired();

            entity.HasOne(pc => pc.Pc)
                .WithMany(p => p.PcComponents)
                .HasForeignKey(pc => pc.PCId)
                .HasConstraintName("PCComponents_PCs")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pc => pc.Component)
                .WithMany(c => c.PcComponents)
                .HasForeignKey(pc => pc.ComponentCode)
                .HasConstraintName("PCComponents_Components");
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "INT", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18) },
            new ComponentManufacturer { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = new DateOnly(1993, 4, 5) },
            new ComponentManufacturer { Id = 3, Abbreviation = "KIN", FullName = "Kingston Technology", FoundationDate = new DateOnly(1987, 10, 17) }
        );

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU0000001", Name = "Core i7-14700K", Description = "20-core desktop processor 14th gen", ComponentManufacturersId = 1, ComponentTypesId = 1 },
            new Component { Code = "GPU0000001", Name = "GeForce RTX 4070", Description = "Mid-range graphics card with DLSS 3", ComponentManufacturersId = 2, ComponentTypesId = 2 },
            new Component { Code = "RAM0000001", Name = "Kingston Fury Beast 16GB", Description = "DDR5 5200MHz RAM module", ComponentManufacturersId = 3, ComponentTypesId = 3 }
        );

        modelBuilder.Entity<Pc>().HasData(
            new Pc { Id = 1, Name = "PowerDesk Pro", Weight = 9.8f, Warranty = 24, CreatedAt = new DateTime(2025, 11, 3, 10, 15, 0), Stock = 7 },
            new Pc { Id = 2, Name = "SlimBox Office", Weight = 3.6f, Warranty = 12, CreatedAt = new DateTime(2025, 9, 21, 8, 0, 0), Stock = 15 },
            new Pc { Id = 3, Name = "RenderStation X", Weight = 11.2f, Warranty = 36, CreatedAt = new DateTime(2026, 1, 7, 14, 30, 0), Stock = 2 }
        );

        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PcComponent { PCId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PcComponent { PCId = 1, ComponentCode = "RAM0000001", Amount = 2 },
            new PcComponent { PCId = 2, ComponentCode = "CPU0000001", Amount = 1 },
            new PcComponent { PCId = 2, ComponentCode = "RAM0000001", Amount = 1 },
            new PcComponent { PCId = 3, ComponentCode = "CPU0000001", Amount = 1 },
            new PcComponent { PCId = 3, ComponentCode = "GPU0000001", Amount = 2 },
            new PcComponent { PCId = 3, ComponentCode = "RAM0000001", Amount = 4 }
        );
    }
}
