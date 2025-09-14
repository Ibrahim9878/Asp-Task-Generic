using AspTaskGeneric_Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;

public class StoreAppDbContext : DbContext
{
    public StoreAppDbContext(DbContextOptions<StoreAppDbContext> options) : base(options)
    {

    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

}

