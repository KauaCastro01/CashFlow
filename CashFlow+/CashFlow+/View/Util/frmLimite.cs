using CashFlow_.Data;
using CashFlow_.Model;
using CashFlow_.Service;


namespace CashFlow_.View.Util
{
    public partial class frmLimite : Form
    {
        private readonly AppDbContext _db;
        private SaldoService _saldoService;
        private HistoricoModel _historicoAtual;
        private HistoricoService _historicoService;
        private SaldoModel saldoAtual;
        private ContaModel ContaModel = new ContaModel();
        private ContaService _contaService;

        public frmLimite(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            InicializarInstancia();
            PopularCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            VerificarCampoFatura();
        }

        private void VerificarCampoFatura()
        {
            decimal fatura = decimal.Parse(txtFatura.Text);
            decimal voucher = decimal.Parse(txtVoucher.Text);
            
            if (fatura < 0)
            {
                ExibirMensagemErro("O limite não pode ser negativo!");
                return;
            }
            if (voucher < 0)
            {
                ExibirMensagemErro("O limite não pode ser negativo!");
                return;
            }
            AtualizarConta(fatura, voucher);
        }

        private void AtualizarConta(decimal fatura, decimal voucher)
        {
            if (_contaService.AtualizarLimite(Properties.Settings.Default.Id, fatura, voucher))
            {
                ExibirMensagemSucesso("Limites atualizado!");
                AbrirFormsConfig();
            }
            else
                ExibirMensagemErro("Erro para atualizar os limites!");
        }


        private void InicializarInstancia()
        {
            _contaService = new ContaService(_db);
            ContaModel = _contaService.RetonarClasse(Properties.Settings.Default.Id);
        }

        private void PopularCampos()
        {
            txtFatura.Text = (ContaModel.LimiteFatura).ToString();
            txtVoucher.Text = (ContaModel.LimiteVoucher).ToString();
        }

        private void txtFatura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            AbrirFormsConfig();
        }

        private void AbrirFormsConfig()
        {
            frmConfig frmConfig = new frmConfig(_db);
            frmConfig.Show();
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

    }
}
