using Microsoft.EntityFrameworkCore;
using NetDesafio.API.Models;

namespace NetDesafio.API.Data
{
    public class NetDesafioDbContext : DbContext
    {
        public NetDesafioDbContext(DbContextOptions<NetDesafioDbContext> options) : base(options)
        {
        }

        public DbSet<LeadsModel> LeadsModels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da tabela LeadsModel
            modelBuilder.Entity<LeadsModel>(entity =>
            {
                entity.ToTable("LeadsModel");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ContactFirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ContactFullName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ContactEmail).IsRequired().HasMaxLength(200);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(200);
                entity.Property(e => e.Suburb).HasMaxLength(200);
                entity.Property(e => e.DateCreated).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.Status).HasDefaultValue(null);
                entity.Property(e => e.Price).HasPrecision(18, 2);
            });
        }
    }
}
