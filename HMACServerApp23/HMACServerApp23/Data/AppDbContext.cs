
using HMACServerApp23.Entities;
using Microsoft.EntityFrameworkCore;

namespace HMACServerApp23.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ApiClient> ApiClients { get; set; }
        public DbSet<ApiClientNonce> ApiClientNonces { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ApiClient>(e =>
            {
                e.HasIndex(x => x.ClientId).IsUnique();
                e.Property(x => x.ClientId).HasMaxLength(100).IsRequired();
                e.Property(x => x.ClientName).HasMaxLength(200).IsRequired();
                e.Property(x => x.EncryptedSecretKey).IsRequired();
            });
            modelBuilder.Entity<ApiClientNonce>(e =>
            {
                e.HasIndex(x => new { x.ApiClientId, x.Nonce }).IsUnique();
                e.Property(x => x.Nonce).HasMaxLength(100).IsRequired();
            });
        }
    }
}
