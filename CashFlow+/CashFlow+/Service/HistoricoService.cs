using CashFlow_.Data;
using CashFlow_.Model;
using Microsoft.EntityFrameworkCore;
namespace CashFlow_.Service
{
    public class HistoricoService
    {
        #region Dependências
        private readonly AppDbContext _db;
        #endregion
        #region Construtor
        public HistoricoService(AppDbContext db)
        {
            _db = db;
        }
        #endregion
        #region Consultas
        public List<HistoricoModel> RetonarHistorico(int Id, string pesquisa)
        {
            try
            {
                if(string.IsNullOrEmpty(pesquisa))
                    return _db.Historico.Where(h => h.UsuarioId == Id).ToList();
                else
                    return _db.Historico.Where(h => h.UsuarioId == Id && EF.Functions.Like(h.Titulo, $"%{pesquisa}%")).ToList();
            }
            catch (Exception ex) { MensagemErro(ex.Message); return null; }
        }

        public List<HistoricoModel> RetonarHistoricoMensal(int Id, string pesquisa)
        {
            try
            {
                var hoje = DateTime.Now;
                if (string.IsNullOrEmpty(pesquisa))
                    return _db.Historico.Where(h => h.UsuarioId == Id && h.Data.Month == hoje.Month && h.Data.Year == hoje.Year).ToList();
                else
                    return _db.Historico.Where(h => h.UsuarioId == Id && h.Data.Month == hoje.Month && h.Data.Year == hoje.Year && EF.Functions.Like(h.Titulo, $"%{pesquisa}%")).ToList();
            }
            catch (Exception ex) { MensagemErro(ex.Message); return null; }
        }

        #endregion
        #region Persistência 
        public bool CriarHistorico(HistoricoModel historicoModel)
        {
            try
            {
                if (historicoModel == null)
                    return false;

                _db.Historico.Add(historicoModel);
                _db.SaveChanges();
                return true;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return false; }
        }

        public bool DeletarHistorico(HistoricoModel historicoModel)
        {
            try
            {
                if (historicoModel == null)
                    return false;

                _db.Historico.Remove(historicoModel);
                _db.SaveChanges();
                return true;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return false; }
        }

        public bool AtualizarHistorico(HistoricoModel historicoModelAntigo, HistoricoModel historicoModelNovo)
        {
            try
            {
                var historicoModelAtual = _db.Historico.FirstOrDefault(h => h.Id == historicoModelAntigo.Id);

                if (historicoModelAtual == null)
                    return false;

                historicoModelAtual.Titulo = historicoModelNovo.Titulo;
                historicoModelAtual.Valor = historicoModelNovo.Valor;
                historicoModelAtual.Tipo = historicoModelNovo.Tipo;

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