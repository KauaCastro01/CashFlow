namespace CashFlow_.Model
{
    public class CartaoModel
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public bool TemCartao { get; set; } = false;
        public decimal Limite { get; set; } = 0;
        public decimal Fatura { get; set; } = 0;
        public DateTime? DataVencimento { get; set; }
    }
}