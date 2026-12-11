using Agroot.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Agroot.Api.Data;

public class AgrootDbContext : DbContext
{
    public AgrootDbContext(DbContextOptions<AgrootDbContext> options)
        : base(options)
    {
        
    }

    public DbSet<Reading> Readings => Set<Reading>();
    
    public DbSet<Alert> Alerts => Set<Alert>();
}
