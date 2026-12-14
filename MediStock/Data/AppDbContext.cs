using MediStock.Models;
using Microsoft.EntityFrameworkCore;

namespace MediStock.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<MedicalSupply> Supplies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MedicalSupply>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.HasIndex(s => s.SupplyCode)
                    .IsUnique();

                entity.Property(s => s.SupplyCode)
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(s => s.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(s => s.Category)
                    .HasMaxLength(50)
                    .IsRequired();
            });
        }
    }
}