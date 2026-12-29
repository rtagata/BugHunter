// Fase 1 - Passo 3
using BugHunter.Domain;
using Microsoft.EntityFrameworkCore;

namespace BugHunter.Infrastructure;

// Contexto do banco SQLite do BugHunter.
// Declara as tabelas de achados e repositorios vigiados e as chaves de cada uma:
// achado pela impressao digital, repositorio pelo endereco.
public sealed class BugHunterDbContext(DbContextOptions<BugHunterDbContext> opcoes)
    : DbContext(opcoes)
{
    public DbSet<Achado> Achados => Set<Achado>();
    public DbSet<RepositorioVigiado> Repositorios => Set<RepositorioVigiado>();

    // Configura chaves e o que nao vai para o banco.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Achado>(e =>
        {
            e.HasKey(a => a.ImpressaoDigital);
            e.Property(a => a.Bandeira).HasConversion<int>();
        });

        modelBuilder.Entity<RepositorioVigiado>(e =>
        {
            e.HasKey(r => r.Endereco);
        });
    }
}