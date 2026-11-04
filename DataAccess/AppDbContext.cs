using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class AppDbContext : DbContext
    {
    
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
        public DbSet<AccountEntity> Accounts => Set<AccountEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CustomerEntity>(entity =>
            {
                entity.HasKey(customer => customer.Id);
                entity.Property(customer => customer.FirstName).IsRequired();
                entity.Property(customer => customer.LastName).IsRequired();
                entity.HasIndex(customer => customer.Email).IsUnique();
                entity.Property(customer => customer.Email).IsRequired();
                entity.Property(customer => customer.birthday).IsRequired();
            });

            modelBuilder.Entity<AccountEntity>(entity =>
            {
                entity.HasKey(account => account.Id);
                entity.HasIndex(account => account.Iban).IsUnique();
                entity.Property(account => account.Iban).IsRequired();
                entity.Property(account => account.Balance).HasPrecision(18, 2).HasDefaultValue(0m);
                entity.HasOne(account => account.Customer)
                    .WithMany(customer => customer.Accounts)
                    .HasForeignKey(account => account.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
