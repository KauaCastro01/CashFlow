using CashFlow_.Model;
using Microsoft.EntityFrameworkCore;

namespace CashFlow_.Data
{
    public class AppDbContext : DbContext
    {
        private readonly string _db;
        public AppDbContext()
        {
            _db = Path.Combine(@"C:\Projetos\CashFlow+\CashFlow+\Data\", "CashFlow.db");
        }

        public AppDbContext(string db)
        {
            _db = db;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite($"Data Source={_db}");

        public DbSet<UsuarioModel> Usuario { get; set; }
        public DbSet<SaldoModel> Saldo { get; set; }
        public DbSet<CartaoModel> Cartao { get; set; }
        public DbSet<HistoricoModel> Historico { get; set; }
        public DbSet<ContaModel> Conta { get; set; }
    }
}
