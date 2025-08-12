using Microsoft.EntityFrameworkCore;
using appChamados.Models;

namespace appChamados.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Funcionario> Funcionarios { get; set; }
    public DbSet<Chamado> Chamados { get; set; }
}
