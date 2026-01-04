using CashFlow_.Data;
using CashFlow_.Model;
using CashFlow_.Service;
using System.Drawing;

namespace CashFlow_
{
    public partial class frmInserirNovosValores : Form
    {
        private readonly AppDbContext _db;
        private SaldoService _saldoService;
        private HistoricoModel _historicoAtual;
        private HistoricoService _historicoService;
        private SaldoModel saldoAtual;

        #region Eventos
        public frmInserirNovosValores(AppDbContext db, HistoricoModel historico = null)
        {
            InitializeComponent();
            _db = db;
            InicializarInstancia(historico);
            InicializarForms();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            AbrirMenuPrincipal();
        }

        private void txtSenha_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            VerificarCampos();
        }

        #endregion
        #region Métodos
        private void InicializarInstancia(HistoricoModel historico)
        {
            _saldoService = new SaldoService(_db);
            _historicoService = new HistoricoService(_db);
            _historicoAtual = historico;
        }

        private void InicializarForms()
        {
            PopularSaldoAtual();
            AdicionarItens();
            VerificarExistenciaHistorico();
        }

        private void VerificarExistenciaHistorico()
        {
            if (_historicoAtual == null)
                cmbOpcao.SelectedIndex = -1;
            else
                ModoEdicao();
        }

        private void ModoEdicao()
        {
            txtTitulo.Text = _historicoAtual.Titulo;
            txtValor.Text = _historicoAtual.Valor.ToString();
            cmbOpcao.SelectedItem = _historicoAtual.Tipo;
        }

        private void PopularSaldoAtual()
        {
            saldoAtual = _saldoService.RetonarSaldoAtual(Properties.Settings.Default.Id);
        }

        public void AdicionarItens()
        {
            cmbOpcao.Items.Add("Lucro");
            cmbOpcao.Items.Add("Gasto");
            cmbOpcao.Items.Add("Fatura");
            cmbOpcao.Items.Add("Voucher");
        }

        private void cmbOpcao_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbOpcao.BackColor = CorPorValor();
        }

        Color CorPorValor()
        {
            if (cmbOpcao.SelectedIndex == 0 || cmbOpcao.SelectedIndex == 3)
                return ColorTranslator.FromHtml("#2BD9C5");
            else
                return ColorTranslator.FromHtml("#E74C3C");
        }

        private void VerificarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtValor.Text) || cmbOpcao.SelectedIndex == -1)
            {
                ExibirMensagemErro("Preencha todos os campos corretamente.");
                return;
            }

            if (!decimal.TryParse(txtValor.Text, out decimal valor))
            {
                ExibirMensagemErro("Digite um valor numérico válido.");
                return;
            }

            if (valor < 1)
            {
                ExibirMensagemErro("O valor deve ser maior que R$ 1,00.");
                return;
            }

            if (_historicoAtual == null)
                InserirValor();
            else
                AtualizarValor();
        }

        private void InserirValor()
        {
            if (_historicoService.CriarHistorico(RegistrarHistorico()))
            {
                ExibirMensagemSucesso("Valor Inserido Com Sucesso!");
                AbrirMenuPrincipal();
            }
            else
                ExibirMensagemErro("Valor Não Inserido!");
        }

        private void AtualizarValor()
        {
            if (_historicoService.AtualizarHistorico(_historicoAtual, PopularClasseHistoricoNovo()))
            {
                ExibirMensagemSucesso("Valor Atualizado Com Sucesso!");
                AbrirMenuPrincipal();
            }
            else
                ExibirMensagemErro("Valor Não Atualizado!");
        }

        private HistoricoModel PopularClasseHistoricoNovo()
        {
            return new HistoricoModel()
            {
                Titulo = txtTitulo.Text,
                Valor = decimal.Parse(txtValor.Text),
                Tipo = cmbOpcao.Text
            };
        }

        private HistoricoModel RegistrarHistorico()
        {
            return new HistoricoModel()
            {
                UsuarioId = Properties.Settings.Default.Id,
                Titulo = txtTitulo.Text,
                Tipo = cmbOpcao.Text,
                Valor = decimal.Parse(txtValor.Text)
            };
        }

        private void AbrirMenuPrincipal()
        {
            frmMenuPrincipal frmMenuPrincipal = new frmMenuPrincipal(_db);
            frmMenuPrincipal.Show();
            this.Close();
        }

        private void ExibirMensagemErro(string mensagem)
        {
            Notificacao.BalloonTipTitle = "Erro";
            Notificacao.BalloonTipText = mensagem;
            Notificacao.BalloonTipIcon = ToolTipIcon.Error;

            Notificacao.ShowBalloonTip(3000);
        }

        private void ExibirMensagemSucesso(string mensagem)
        {
            Notificacao.BalloonTipTitle = "Sucesso";
            Notificacao.BalloonTipText = mensagem;
            Notificacao.BalloonTipIcon = ToolTipIcon.Info;

            Notificacao.ShowBalloonTip(3000);
        }

        #endregion
    }
}
