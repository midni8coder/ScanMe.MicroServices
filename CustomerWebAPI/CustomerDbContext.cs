using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

public class CustomerDbContext : DbContext
{
    public CustomerDbContext(DbContextOptions<CustomerDbContext> options) : base(options)
    {
        try
        {
            var  databaseCreator = Database.GetService<IDatabaseCreator>() as RelationalDatabaseCreator;
            if (databaseCreator != null)
            {
                if (!databaseCreator.CanConnect()) databaseCreator.Create();
                if (!databaseCreator.HasTables()) databaseCreator.CreateTables();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating database: {ex.Message}");
        }

    }
    public DbSet<CustomerWebAPI.Models.Customer> Customers { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CustomerWebAPI.Models.Customer>()
            .ToTable("customer", "dbo")
            .HasKey(c => c.CustomerId);
        modelBuilder.Entity<CustomerWebAPI.Models.Customer>()
            .Property(c => c.CustomerId)
            .HasColumnName("customer_id")
            .ValueGeneratedOnAdd();
        modelBuilder.Entity<CustomerWebAPI.Models.Customer>()
            .Property(c => c.CustomerName)
            .HasColumnName("customer_name");
        modelBuilder.Entity<CustomerWebAPI.Models.Customer>()
            .Property(c => c.MobileNumber)
            .HasColumnName("mobile_number");
        modelBuilder.Entity<CustomerWebAPI.Models.Customer>()
            .Property(c => c.Email)
            .HasColumnName("email");
    }
}