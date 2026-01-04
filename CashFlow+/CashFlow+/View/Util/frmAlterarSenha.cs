using CashFlow_.Data;
using CashFlow_.Service;
using CashFlow_.Utility;
using System.Security.Cryptography;

namespace CashFlow_.Forms
{
    public partial class frmAlterarSenha : Form
    {
        Hash HashSenha = new Hash(SHA256.Create());
        private readonly AppDbContext _db;
        private readonly UsuarioService _usuarioService;

        #region Eventos
        public frmAlterarSenha(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            _usuarioService = new UsuarioService(_db);
        }

        private void btnAlterarSenha_Click(object sender, EventArgs e)
        {
            VerificarCampos();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            AbrirMenuConfig();
        }
        #endregion
        #region Métodos
        private void AbrirMenuConfig()
        {
            frmConfig frmConfig = new frmConfig(_db);
            frmConfig.Show();
            this.Close();
        }

        private void VerificarCampos()
        {
            string senhaAtual = _usuarioService.RetonarSenha(Properties.Settings.Default.Id);

            if (HashSenha.CriptografarSenha(txtSenhaAtual.Text) != senhaAtual)
            {
                ExibirMensagemErro("A senha atual está incorreta.");
                return;
            }
            if (string.IsNullOrEmpty(txtSenhaAtual.Text) || txtSenhaAtual.Text.Length < 6)
            {
                ExibirMensagemErro("A senha atual deve ter pelo menos 6 caracteres.");
                return;
            }
            if (txtSenhaNova.Text == txtSenhaAtual.Text)
            {
                ExibirMensagemErro("A nova senha deve ser diferente da senha atual.");
                return;
            }
            if (string.IsNullOrEmpty(txtSenhaNova.Text) || txtSenhaNova.Text.Length < 6)
            {
                ExibirMensagemErro("A nova senha deve ter pelo menos 6 caracteres.");
                return;
            }
            if (txtSenhaNova.Text != txtSenhaNovamente.Text)
            {
                ExibirMensagemErro("As senhas não coincidem.");
                return;
            }

            AlterarSenha();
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

        private void AlterarSenha()
        {
            if (_usuarioService.AlterarSenha(Properties.Settings.Default.Id, HashSenha.CriptografarSenha(txtSenhaNova.Text)))
            {
                ExibirMensagemSucesso("Senha Alterada Com Sucesso!");
                AbrirMenuConfig();
            }
        }

        private void cBoxMostarSenha_CheckedChanged(object sender, EventArgs e)
        {
            txtSenhaAtual.UseSystemPasswordChar = !cBoxMostarSenha.Checked;
            txtSenhaNova.UseSystemPasswordChar = !cBoxMostarSenha.Checked;
            txtSenhaNovamente.UseSystemPasswordChar = !cBoxMostarSenha.Checked;
        }
        #endregion
    }
}
