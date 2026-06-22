using Microsoft.EntityFrameworkCore;
using ReceitasAPI.Models;

namespace livro.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<CadastrarLivros> CadastrarLivros => Set<CadastrarLivros>();
    public DbSet<LivrosDisponiveis> LivrosDisponiveis => Set<LivrosDisponiveis>();
    public DbSet<LivrosEmprestados> LivrosEmprestados => Set<LivrosEmprestados>();
}