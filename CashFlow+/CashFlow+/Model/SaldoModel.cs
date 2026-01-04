namespace CashFlow_.Model
{
    public class SaldoModel
    {
        public int Id { get; set; }
        public int UsuarioID { get; set; }
        public decimal SaldoTotal { get; set; } = 0;
        public decimal Lucro { get; set; } = 0;
        public decimal Gasto { get; set; } = 0;
    }
}
