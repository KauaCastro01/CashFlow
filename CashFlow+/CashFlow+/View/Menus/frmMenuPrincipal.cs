using CashFlow_.Data;
using CashFlow_.DTO;
using CashFlow_.Service;
using CashFlow_.Model;

namespace CashFlow_
{
    public partial class frmMenuPrincipal : Form
    {
        private readonly AppDbContext _db;
        private readonly SaldoService _saldoService;
        private readonly ContaService _contaService;
        private SaldoDTO _saldoDTO = new SaldoDTO();
        private ContaModel _contaModel = new ContaModel();

        #region Eventos
        public frmMenuPrincipal(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            _saldoService = new SaldoService(_db);
            _contaService = new ContaService(_db);
            _contaModel = _contaService.RetonarClasse(Properties.Settings.Default.Id);
            cmbFiltro.SelectedIndex = 0;
            InicializarForms();

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            frmConfig frmConfig = new frmConfig(_db);
            frmConfig.Show();
            this.Close();
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            frmInserirNovosValores frmInserirNovosValores = new frmInserirNovosValores(_db);
            frmInserirNovosValores.Show();
            this.Close();
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            frmEdicao frmEdicao = new frmEdicao(_db);
            frmEdicao.Show();
            this.Close();
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopularMensalTodos();
            PopularValores();
            ColorirLabelsValores();
        }

        #endregion

        #region Métodos
        private void InicializarForms()
        {
            PopularMensalTodos();
            PopularValores();
            ColorirLabelsValores();
            DataHoje();
            PopularSaldoUser();
            LabelsVisible();
        }

        private void PopularValores()
        {
            int id = Properties.Settings.Default.Id;
            lblTotal.Text = (_saldoDTO.Lucro - _saldoDTO.Gasto).ToString("C2");
            lblLucro.Text = _saldoDTO.Lucro.ToString("C2");
            lblGastos.Text = _saldoDTO.Gasto.ToString("C2");
            lblFatura.Text = (_contaModel.LimiteFatura - _saldoDTO.Fatura).ToString("C2");
            lblVoucher.Text = (_contaModel.LimiteVoucher - _saldoDTO.Voucher).ToString("C2");
        }

        private void PopularSaldoUser()
        {
            _saldoDTO = _saldoService.RetonarSaldo(Properties.Settings.Default.Id);
            Properties.Settings.Default.SaldoAtual = _saldoDTO.SaldoTotal;
        }
        private void PopularContaUser()
        {
            _contaModel = _contaService.RetonarClasse(Properties.Settings.Default.Id);
        }

        private void ColorirLabelsValores()
        {
            int id = Properties.Settings.Default.Id;
            lblTotal.ForeColor = CorPorValor(_saldoDTO.Lucro - _saldoDTO.Gasto);
            lblLucro.ForeColor = CorPorValor(_saldoDTO.Lucro);
            lblGastos.ForeColor = CorPorValorGastos(_saldoDTO.Gasto);
            lblFatura.ForeColor = CorPorValor((_contaModel.LimiteFatura - _saldoDTO.Fatura));
            lblVoucher.ForeColor = CorPorValor(_contaModel.LimiteVoucher - _saldoDTO.Voucher);
        }

        private void LabelsVisible()
        {
            label3.Visible = _contaModel.CartaoCredito;
            lblFatura.Visible = _contaModel.CartaoCredito;
            label7.Visible = _contaModel.Voucher;
            lblVoucher.Visible = _contaModel.Voucher;
        }

        public void DataHoje()
        {
            DateTime dataAtual = DateTime.Now;
            lblMesAnoAtual.Text = dataAtual.ToString("MM/yyyy");
        }

        Color CorPorValor(decimal valor)
        {
            if (valor > 0)
                return ColorTranslator.FromHtml("#2BD9C5");
            else if (valor < 0)
                return ColorTranslator.FromHtml("#E74C3C");
            else
                return ColorTranslator.FromHtml("#B0B8C1");
        }

        Color CorPorValorGastos(decimal valor)
        {
            if (valor < 0)
                return ColorTranslator.FromHtml("#2BD9C5");
            else if (valor > 0)
                return ColorTranslator.FromHtml("#E74C3C");
            else
                return ColorTranslator.FromHtml("#B0B8C1");
        }

        public void PopularMensalTodos()
        {
            int Id = Properties.Settings.Default.Id;

            if (cmbFiltro.SelectedIndex == 0)
            {
                _saldoDTO.Lucro = _saldoService.RetonarLucroMensal(Id);
                _saldoDTO.Gasto = _saldoService.RetonarGastoMensal(Id);
                _saldoDTO.Fatura = _saldoService.RetonarFaturaMensal(Id);
                _saldoDTO.Voucher = _saldoService.RetonarVoucherMensal(Id);
            }
            else
            {
                _saldoDTO.Lucro = _saldoService.RetonarLucro(Id);
                _saldoDTO.Gasto = _saldoService.RetonarGasto(Id);
                _saldoDTO.Fatura = _saldoService.RetonarFatura(Id);
                _saldoDTO.Voucher = _saldoService.RetonarVoucher(Id);
            }
        }

        #endregion

        
    }
}
