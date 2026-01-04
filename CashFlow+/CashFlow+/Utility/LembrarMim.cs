namespace CashFlow_.Utility
{
    public class LembrarMim
    {
        public void SalvarDadosLogin(string usuario, string senha)
        {
            Properties.Settings.Default.Usuario = usuario;
            Properties.Settings.Default.Senha = senha;
            Properties.Settings.Default.LembrarDeMim = true;
            Properties.Settings.Default.Save();
        }

        public void DeletarDadosLogin()
        {
            Properties.Settings.Default.Usuario = "";
            Properties.Settings.Default.Senha = "";
            Properties.Settings.Default.LembrarDeMim = false;
            Properties.Settings.Default.Save();
        }
    }
}
