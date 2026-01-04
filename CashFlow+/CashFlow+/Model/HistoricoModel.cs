namespace CashFlow_.Model
{
    public class HistoricoModel
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Titulo { get; set; }
        public string? Categoria { get; set; } = "";
        public string Tipo { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; } = DateTime.Now;
    }
}