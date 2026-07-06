using DarkoAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkoAccounting.Infrastructure.Persistence;

public class DarkoAccountingDbContext : DbContext
{
    public DarkoAccountingDbContext(DbContextOptions<DarkoAccountingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DarkoAccountingDbContext).Assembly);
    }
}