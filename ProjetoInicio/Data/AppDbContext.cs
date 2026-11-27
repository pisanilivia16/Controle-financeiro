using Microsoft.EntityFrameworkCore;
using ProjetoInicio.Models;

namespace ProjetoInicio.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<ContaFinanceira> Contas => Set<ContaFinanceira>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Lancamento> Lancamentos => Set<Lancamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Lançamento aponta para conta, categoria e usuário. Usamos Restrict para evitar
        // "múltiplos caminhos de cascade" no SQL Server (por isso, excluir conta/categoria
        // com lançamentos é bloqueado nos controllers).
        modelBuilder.Entity<Lancamento>(e =>
        {
            e.HasOne(l => l.Conta).WithMany(c => c.Lancamentos)
                .HasForeignKey(l => l.ContaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(l => l.Categoria).WithMany(c => c.Lancamentos)
                .HasForeignKey(l => l.CategoriaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(l => l.Usuario).WithMany()
                .HasForeignKey(l => l.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
