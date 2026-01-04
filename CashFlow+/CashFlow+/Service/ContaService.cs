using CashFlow_.Data;
using CashFlow_.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow_.Service
{
    public class ContaService
    {
        private readonly AppDbContext _db;

        public ContaService(AppDbContext db)
        {
            _db = db;
        }

        public void CriarConta(ContaModel contaModel)
        {
            try
            {
                if (contaModel == null)
                    return;

                _db.Conta.Add(contaModel);
                _db.SaveChanges();
                return;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return; }
        }

        public ContaModel RetonarClasse(int Id)
        {
            return _db.Conta.FirstOrDefault(c => c.UsuarioId == Id);
        }

        public bool AtualizarLimite(int Id, decimal fatura, decimal voucher)
        {
            try
            {
                var contaAtual = _db.Conta.FirstOrDefault(c => c.UsuarioId == Id);

                if (contaAtual == null)
                    return false;

                contaAtual.LimiteFatura = fatura;
                contaAtual.LimiteVoucher = voucher;
                _db.SaveChanges();
                return true;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return false; }
        }

        public bool AtualizarCartoes(int Id, bool fatura, bool voucher)
        {
            try
            {
                var contaAtual = _db.Conta.FirstOrDefault(c => c.UsuarioId == Id);

                if (contaAtual == null)
                    return false;

                contaAtual.CartaoCredito = fatura;
                contaAtual.Voucher = voucher;
                _db.SaveChanges();
                return true;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return false; }
        }


        private void MensagemErro(string erro)
        {
            MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

    }
}
