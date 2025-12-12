using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;
    public DbSet<BookDeactivation> BookDeactivations { get; set; } = null!;
    public DbSet<BookLiquidation> BookLiquidations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Book
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Author)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.ISBN)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasIndex(e => e.ISBN)
                .IsUnique();

            entity.Property(e => e.Publisher)
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.HasMany(e => e.Loans)
                .WithOne(e => e.Book)
                .HasForeignKey(e => e.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Deactivation)
                .WithOne(e => e.Book)
                .HasForeignKey<BookDeactivation>(e => e.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de Loan
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.BorrowerName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.BorrowerEmail)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.BorrowerPhone)
                .HasMaxLength(20);

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.HasIndex(e => e.BorrowerEmail);
            entity.HasIndex(e => e.Status);
        });

        // Configuración de BookDeactivation
        modelBuilder.Entity<BookDeactivation>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Reason)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.DeactivatedBy)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasOne(e => e.Liquidation)
                .WithOne(e => e.BookDeactivation)
                .HasForeignKey<BookLiquidation>(e => e.BookDeactivationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.BookId)
                .IsUnique();
        });

        // Configuración de BookLiquidation
        modelBuilder.Entity<BookLiquidation>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.OriginalPrice)
                .HasPrecision(18, 2);

            entity.Property(e => e.DiscountPercentage)
                .HasPrecision(5, 2);

            entity.Property(e => e.LiquidationPrice)
                .HasPrecision(18, 2);

            entity.Property(e => e.Notes)
                .HasMaxLength(500);

            entity.HasIndex(e => e.BookDeactivationId)
                .IsUnique();
        });
    }
}
