using inmobiliaria_backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace inmobiliaria_backend.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Owner> Owners { get; set; }
    public DbSet<Property> Properties { get; set; }
    public DbSet<PropertyImage> PropertyImages { get; set; }
    public DbSet<PropertyTrace> PropertyTraces { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Owner configuration
        modelBuilder.Entity<Owner>(entity =>
        {
            entity.HasKey(e => e.IdOwner);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Photo).HasMaxLength(500);
            entity.Property(e => e.Birthday).IsRequired();

            // Relationships
            entity.HasMany(e => e.Properties)
                  .WithOne(e => e.Owner)
                  .HasForeignKey(e => e.IdOwner)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Property configuration
        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasKey(e => e.IdProperty);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Price).IsRequired();
            entity.Property(e => e.CodeInternal).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Year).IsRequired();
            entity.Property(e => e.IdOwner).IsRequired();

            // Relationships
            entity.HasOne(e => e.Owner)
                  .WithMany(e => e.Properties)
                  .HasForeignKey(e => e.IdOwner)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.PropertyImages)
                  .WithOne(e => e.Property)
                  .HasForeignKey(e => e.IdProperty)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.PropertyTraces)
                  .WithOne(e => e.Property)
                  .HasForeignKey(e => e.IdProperty)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // PropertyImage configuration
        modelBuilder.Entity<PropertyImage>(entity =>
        {
            entity.HasKey(e => e.IdPropertyImage);
            entity.Property(e => e.File).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Enabled).IsRequired();
            entity.Property(e => e.IdProperty).IsRequired();

            // Relationship
            entity.HasOne(e => e.Property)
                  .WithMany(e => e.PropertyImages)
                  .HasForeignKey(e => e.IdProperty)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // PropertyTrace configuration
        modelBuilder.Entity<PropertyTrace>(entity =>
        {
            entity.HasKey(e => e.IdPropertyTrace);
            entity.Property(e => e.DateSale).IsRequired();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Value).IsRequired();
            entity.Property(e => e.Tax).IsRequired();
            entity.Property(e => e.IdProperty).IsRequired();

            // Relationship
            entity.HasOne(e => e.Property)
                  .WithMany(e => e.PropertyTraces)
                  .HasForeignKey(e => e.IdProperty)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}