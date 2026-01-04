using CashFlow_.Data;

namespace CashFlow_.Forms
{
    public partial class frmAvaliacao : Form
    {
        private readonly AppDbContext _db;

        #region Eventos
        public frmAvaliacao(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
        }

        private void AbrirFormsConfig()
        {
            frmConfig frmConfig = new frmConfig(_db);
            frmConfig.Show();
            this.Close();
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            EnivarAvaliacao();
        }
        private void btnSair_Click(object sender, EventArgs e)
        {
            AbrirFormsConfig();
        }
        #endregion
        #region Eventos
        private void ExibirMensagemSucesso(string mensagem)
        {
            Notificacao.BalloonTipTitle = "Sucesso";
            Notificacao.BalloonTipText = mensagem;
            Notificacao.BalloonTipIcon = ToolTipIcon.Info;
            Notificacao.ShowBalloonTip(3000);
        }

        private void EnivarAvaliacao()
        {
            ExibirMensagemSucesso("Obrigado pela avaliação");
            AbrirFormsConfig();
        }
        #endregion       
    }
}
  