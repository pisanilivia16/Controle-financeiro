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
    public DbSet<Orcamento> Orcamentos => Set<Orcamento>();
    public DbSet<Meta> Metas => Set<Meta>();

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

        // Um orçamento por categoria e usuário. Restrict na categoria evita "múltiplos caminhos de cascade"
        // (o CategoriasController apaga os orçamentos da categoria antes de excluí-la).
        modelBuilder.Entity<Orcamento>(e =>
        {
            e.HasIndex(o => new { o.UsuarioId, o.CategoriaId }).IsUnique();
            e.HasOne(o => o.Categoria).WithMany()
                .HasForeignKey(o => o.CategoriaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.Usuario).WithMany()
                .HasForeignKey(o => o.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Meta>()
            .HasOne(m => m.Usuario).WithMany()
            .HasForeignKey(m => m.UsuarioId).OnDelete(DeleteBehavior.Cascade);
    }
}
