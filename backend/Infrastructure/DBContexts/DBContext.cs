using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DBContexts;

public class DBContext : DbContext
{
    public DbSet<Product>  Productos { get; set; }
    
    public DBContext(DbContextOptions<DBContext> options) : base(options)
    {
        
    }
}