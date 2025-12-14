using CalangosTec.Models;
using Microsoft.EntityFrameworkCore;

namespace CalangosTec.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Doador> Doadores { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Donatario> Donatarios { get; set; }
        public DbSet<Doacao> Doacoes { get; set; }
        public DbSet<Saida> Saidas { get; set; }
    }
}