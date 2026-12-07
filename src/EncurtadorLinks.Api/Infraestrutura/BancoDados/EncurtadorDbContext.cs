using EncurtadorLinks.Api.Dominio;
using Microsoft.EntityFrameworkCore;

namespace EncurtadorLinks.Api.Infraestrutura.BancoDados;

public sealed class EncurtadorDbContext : DbContext
{
    public EncurtadorDbContext(DbContextOptions<EncurtadorDbContext> options)
        : base(options)
    {
    }

    public DbSet<Link> Links => Set<Link>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EncurtadorDbContext).Assembly);
    }
}
