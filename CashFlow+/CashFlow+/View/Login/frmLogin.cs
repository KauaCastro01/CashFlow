using CashFlow_.Data;
using CashFlow_.Service;
using CashFlow_.Utility;
using System.Security.Cryptography;

namespace CashFlow_
{
    public partial class frmLogin : Form
    {
        private readonly Hash hash = new Hash(SHA512.Create());
        private LembrarMim LembrarMimData = new LembrarMim();
        private readonly AppDbContext _db;
        private readonly UsuarioService _usuarioService;

        #region Eventos
        public frmLogin(AppDbContext db)
        {
            InitializeComponent();
            VerificarLembrarDeMim();
            _db = db;
            _usuarioService = new UsuarioService(_db);
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            if (!Sessao.TrocarConta)
                LoginAutomatico();
        }

        private void cBoxMostarSenha_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !cBoxMostarSenha.Checked;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1(_db);
            form1.Show();
            this.Close();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void cBoxLembrarDeMim_CheckedChanged(object sender, EventArgs e)
        {
            if (cBoxLembrarDeMim.Checked)
                LembrarMimData.SalvarDadosLogin(txtUsuario.Text, txtSenha.Text);
            else
                LembrarMimData.DeletarDadosLogin();
        }
        #endregion

        #region Metodos
        public void VerificarLembrarDeMim()
        {
            if (!string.IsNullOrEmpty(Properties.Settings.Default.Usuario))
            {
                txtUsuario.Text = Properties.Settings.Default.Usuario;
                txtSenha.Text = Properties.Settings.Default.Senha;
                cBoxLembrarDeMim.Checked = Properties.Settings.Default.LembrarDeMim;
            }
        }

        private void MensagemErro(string mensagem)
        {
            Notificacao.BalloonTipTitle = "Erro";
            Notificacao.BalloonTipText = mensagem;
            Notificacao.BalloonTipIcon = ToolTipIcon.Error;
            Notificacao.ShowBalloonTip(1000);
        }

        private void Login()
        {
            if (_usuarioService.Login(txtUsuario.Text, hash.CriptografarSenha(txtSenha.Text)))
                AbrirMenuPrincipal();
            else
            {
                MensagemErro("Usuário ou senha incorretos.");
            }
                
        }

        private void LoginAutomatico()
        {
            if (_usuarioService.Login(txtUsuario.Text, hash.CriptografarSenha(txtSenha.Text)))
                AbrirMenuPrincipal();
        }

        private void SalvarIdTemporairamente()
        {
            Properties.Settings.Default.Id = _usuarioService.ObterId(txtUsuario.Text, hash.CriptografarSenha(txtSenha.Text));
        }

        private void AbrirMenuPrincipal()
        {
            SalvarIdTemporairamente();
            frmMenuPrincipal frmMenuPrincipal = new frmMenuPrincipal(_db);
            frmMenuPrincipal.Show();
            this.Close();
        }
        #endregion
    }
}
