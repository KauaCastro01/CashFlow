using CashFlow_.Data;
using CashFlow_.Model;
using CashFlow_.Service;
using CashFlow_.Utility;
using System.Security.Cryptography;

namespace CashFlow_
{
    public partial class frmCadastro : Form
    {
        private readonly Hash hash = new Hash(SHA512.Create());
        private readonly AppDbContext _db;
        private readonly UsuarioService _usuarioService;
        private readonly SaldoService _saldoService;
        private readonly ContaService _contaService;

        #region Eventos
        public frmCadastro(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            _usuarioService = new UsuarioService(_db);
            _saldoService = new SaldoService(_db);
            _contaService = new ContaService(_db);
        }

        private void cBoxMostarSenha_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !cBoxMostarSenha.Checked;
            txtSenhaNovamente.UseSystemPasswordChar = !cBoxMostarSenha.Checked;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1(_db);
            form1.Show();
            this.Close();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            VerificarUsuario();
        }
        #endregion

        #region Metodos

        private void MensagemErro(string mensagem)
        {
            Notificacao.BalloonTipTitle = "Erro";
            Notificacao.BalloonTipText = mensagem;
            Notificacao.BalloonTipIcon = ToolTipIcon.Error;
            Notificacao.ShowBalloonTip(3000);
        }

        private void VerificarUsuario()
        {
            if (string.IsNullOrEmpty(txtNome.Text) || txtNome.Text.Length < 4)
                MensagemErro("O nome deve ter pelo menos 4 caracteres.");
            else if (string.IsNullOrEmpty(txtBoxUsuario.Text) || txtBoxUsuario.Text.Length < 4)
                MensagemErro("O usuário deve ter pelo menos 4 caracteres.");
            else if (string.IsNullOrEmpty(txtSenha.Text) || txtSenha.Text.Length < 6)
                MensagemErro("A senha deve ter pelo menos 6 caracteres.");
            else if (txtSenha.Text != txtSenhaNovamente.Text)
                MensagemErro("As senhas não coincidem.");
            else
                CadastrarUsuario();
        }

        private UsuarioModel PopularClasseUsuario()
        {
            return new UsuarioModel
            {
                Nome = txtNome.Text,
                Usuario = txtBoxUsuario.Text,
                Senha = hash.CriptografarSenha(txtSenha.Text),
            };
        }

        private SaldoModel PopularClasseSaldo(int id)
        {
            return new SaldoModel
            {
                UsuarioID = id,
                SaldoTotal = 0,
                Lucro = 0,
                Gasto = 0
            };
        }

        private ContaModel PopularClasseConta(int id)
        {
            return new ContaModel
            {
                UsuarioId = id,
                CartaoCredito = false,
                LimiteFatura = 0,
                Voucher = false,
                LimiteVoucher = 0
            };
        }

        private void CadastrarUsuario()
        {
            if (_usuarioService.Cadastrar(PopularClasseUsuario()))
            {
                int Id = _usuarioService.ObterId(txtBoxUsuario.Text, hash.CriptografarSenha(txtSenha.Text));
                _saldoService.CriarConta(PopularClasseSaldo(Id));
                _contaService.CriarConta(PopularClasseConta(Id));
                Properties.Settings.Default.Id = Id;
                AbrirMenuPrincipal();
            }
            else
                MensagemErro("Usuário já cadastrado.");
        }

        private void AbrirMenuPrincipal()
        {
            frmMenuPrincipal frmMenuPrincipal = new frmMenuPrincipal(_db);
            frmMenuPrincipal.Show();
            this.Close();
        }
        #endregion
    }
}
