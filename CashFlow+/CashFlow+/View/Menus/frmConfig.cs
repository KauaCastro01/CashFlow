using CashFlow_.Data;
using CashFlow_.Forms;
using CashFlow_.Model;
using CashFlow_.Service;
using CashFlow_.Utility;
using CashFlow_.View.Util;

namespace CashFlow_
{
    public partial class frmConfig : Form
    {
        private readonly AppDbContext _db;
        private readonly ContaService _contaService;
        private ContaModel _contaModel = new ContaModel();


        public frmConfig(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            _contaService = new ContaService(_db);
            _contaModel = _contaService.RetonarClasse(Properties.Settings.Default.Id);
            PopularCheckBox();
        }

        private void PopularCheckBox()
        {
            cBoxCartao.Checked = _contaModel.CartaoCredito;
            cBoxVoucher.Checked = _contaModel.Voucher;
        }

        private void chkBoxMensal_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (_contaService.AtualizarCartoes(Properties.Settings.Default.Id, cBoxCartao.Checked, cBoxVoucher.Checked))
                ExibirMensagemSucesso("Atualizado com sucesso!");
            else
                ExibirMensagemErro("Erro para atualizar!");
        }

        private void txtBoxDia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal frmmenuPrincipal = new frmMenuPrincipal(_db);
            frmmenuPrincipal.Show();
            this.Close();
        }

        private void btnAlterarConta_Click(object sender, EventArgs e)
        {
            Sessao.TrocarConta = true;
            Form1 form1 = new Form1(_db);
            form1.Show();
            this.Close();
        }

        private void btnAlterarSenha_Click(object sender, EventArgs e)
        {
            frmAlterarSenha frmAlterarSenha = new frmAlterarSenha(_db);
            frmAlterarSenha.Show();
            this.Close();
        }

        private void btnAvaliação_Click(object sender, EventArgs e)
        {
            frmAvaliacao frm = new frmAvaliacao(_db);
            frm.Show();
            this.Close();
        }

        private void btnLimites_Click(object sender, EventArgs e)
        {
            frmLimite frmLimite = new frmLimite(_db);
            frmLimite.Show();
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