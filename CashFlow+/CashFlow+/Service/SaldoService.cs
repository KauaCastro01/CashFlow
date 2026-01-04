using CashFlow_.Data;
using CashFlow_.DTO;
using CashFlow_.Model;


namespace CashFlow_.Service
{
    public class SaldoService
    {
        private readonly AppDbContext _db;
        public DateTime Data { get; set; }

        #region Construtor
        public SaldoService(AppDbContext db)
        {
            _db = db;
        }
        #endregion

        #region Consultas
        public SaldoDTO RetonarSaldo(int Id)
        {
            try
            {
                if (!_db.Usuario.Any(u => u.Id == Id))
                    return null;

                var usuarioDados = _db.Saldo.FirstOrDefault(u => u.UsuarioID == Id);
                if (usuarioDados == null)
                    return null;

                return new SaldoDTO()
                {
                    SaldoTotal = usuarioDados.SaldoTotal,
                    Lucro = usuarioDados.Lucro,
                    Gasto = usuarioDados.Gasto
                };
            }
            catch (Exception ex) { MensagemErro(ex.Message); return null; }
        }

        public SaldoModel RetonarSaldoAtual(int Id)
        {
            try
            {
                if (!_db.Saldo.Any(u => u.UsuarioID == Id))
                    return null;

                var usuarioDados = _db.Saldo.FirstOrDefault(u => u.UsuarioID == Id);
                if (usuarioDados == null)
                    return null;

                return usuarioDados;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return null; }
        }

        public decimal RetonarLucro(int Id)
        {
            decimal lucro = 0;
            try
            {
                var usuarioDados = _db.Historico.Where(u => u.Tipo == "Lucro" && u.UsuarioId == Id).ToList();
                foreach (var item in usuarioDados)
                    lucro += item.Valor;

                return lucro;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return lucro; }
        }

        public decimal RetonarGasto(int Id)
        {
            decimal Gasto = 0;
            try
            {
                var usuarioDados = _db.Historico.Where(u => u.Tipo == "Gasto" && u.UsuarioId == Id).ToList();
                foreach (var item in usuarioDados)
                    Gasto += item.Valor;

                return Gasto;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return Gasto; }
        }

        public decimal RetonarFatura(int Id)
        {
            decimal Fatura = 0;
            try
            {
                var usuarioDados = _db.Historico.Where(u => u.Tipo == "Fatura" && u.UsuarioId == Id).ToList();
                foreach (var item in usuarioDados)
                    Fatura += item.Valor;

                return Fatura;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return Fatura; }
        }

        public decimal RetonarVoucher(int Id)
        {
            decimal Fatura = 0;
            try
            {
                var usuarioDados = _db.Historico.Where(u => u.Tipo == "Voucher" && u.UsuarioId == Id).ToList();
                foreach (var item in usuarioDados)
                    Fatura += item.Valor;

                return Fatura;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return Fatura; }
        }

        public decimal RetonarLucroMensal(int Id)
        {
            try
            {
                var hoje = DateTime.Now;
                return _db.Historico.Where(h => h.UsuarioId == Id && h.Tipo == "Lucro" && h.Data.Month == hoje.Month && h.Data.Year == hoje.Year).Sum(h => h.Valor);
            }
            catch (Exception ex) { MensagemErro(ex.Message); return 0; }
        }

        public decimal RetonarGastoMensal(int Id)
        {
            try
            {
                var hoje = DateTime.Now;
                return _db.Historico.Where(h => h.UsuarioId == Id && h.Tipo == "Gasto" && h.Data.Month == hoje.Month &&h.Data.Year == hoje.Year).Sum(h => h.Valor);
            }
            catch (Exception ex) { MensagemErro(ex.Message); return 0; }
        }

        public decimal RetonarFaturaMensal(int Id)
        {
            try
            {
                var hoje = DateTime.Now;
                return _db.Historico.Where(h => h.UsuarioId == Id && h.Tipo == "Fatura" && h.Data.Month == hoje.Month && h.Data.Year == hoje.Year).Sum(h => h.Valor);
            }
            catch (Exception ex) { MensagemErro(ex.Message); return 0; }
        }

        public decimal RetonarVoucherMensal(int Id)
        {
            decimal Fatura = 0;
            try
            {
                var hoje = DateTime.Now;
                return _db.Historico.Where(h => h.UsuarioId == Id && h.Tipo == "Voucher" && h.Data.Month == hoje.Month && h.Data.Year == hoje.Year).Sum(h => h.Valor);
            }
            catch (Exception ex) { MensagemErro(ex.Message); return Fatura; }
        }

        #endregion
        #region Persistência
        public void CriarConta(SaldoModel saldoModel)
        {
            try
            {
                if (saldoModel == null)
                    return;

                _db.Saldo.Add(saldoModel);
                _db.SaveChanges();
                return;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return; }
        }

        public bool InserirValor(SaldoModel saldoNovo)
        {
            try
            {
                if (saldoNovo == null)
                    return false;

                var saldoAtual = _db.Saldo.FirstOrDefault(u => u.UsuarioID == saldoNovo.UsuarioID);

                if (saldoAtual == null)
                    return false;

                saldoAtual.Lucro = saldoNovo.Lucro;
                saldoAtual.Gasto = saldoNovo.Gasto;
                _db.Update(saldoNovo);
                _db.SaveChanges();
                return true;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return false; }
        }
        #endregion

        private void MensagemErro(string erro)
        {
            MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}