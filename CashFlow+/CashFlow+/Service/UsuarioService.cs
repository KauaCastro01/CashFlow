using CashFlow_.Data;
using CashFlow_.Model;

namespace CashFlow_.Service
{
    internal class UsuarioService
    {
        private readonly AppDbContext _db;

        public UsuarioService(AppDbContext db)
        {
            _db = db;
        }

        #region Consultas
        public bool Login(string usuario, string senha)
        {
            try
            {
                return _db.Usuario.Any(u => u.Usuario == usuario && u.Senha == senha);
            }
            catch (Exception ex) { MensagemErro(ex.Message); return false; }
        }

        public int ObterId(string usuario, string senha)
        {
            try
            {
                var Usuario = _db.Usuario.FirstOrDefault(u => u.Usuario == usuario && u.Senha == senha);
                return Usuario.Id;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return 0; }
        }

        public string RetonarSenha(int ID)
        {
            try
            {
                UsuarioModel usuario = _db.Usuario.FirstOrDefault(u => u.Id == ID);
                return usuario.Senha;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return ""; }
        }

        #endregion
        #region Persistência
        public bool Cadastrar(UsuarioModel usuarioNovo)
        {
            try
            {
                if (usuarioNovo == null)
                    return false;

                if (_db.Usuario.Any(u => u.Usuario == usuarioNovo.Usuario))
                {
                    MensagemErro("Nome de usuário, já existe!");
                    return false;
                }


                _db.Usuario.Add(usuarioNovo);
                _db.SaveChanges();
                return true;
            }
            catch (Exception ex) { MensagemErro(ex.Message); return false; }
        }

        public bool AlterarSenha(int Id, string senhaNova)
        {
            try
            {
                var usuario = _db.Usuario.FirstOrDefault(us => us.Id == Id);

                if (usuario == null)
                    return false;

                usuario.Senha = senhaNova;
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
