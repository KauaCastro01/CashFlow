using CashFlow_.Data;
using CashFlow_.Service;
using CashFlow_.Model;
using CashFlow_.Relatorio;

namespace CashFlow_
{
    public partial class frmEdicao : Form
    {
        private readonly AppDbContext _db;
        private readonly HistoricoService _historicoService;
        private readonly RelatorioGeral relatorioGeral = new RelatorioGeral();

        #region Eventos
        public frmEdicao(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            _historicoService = new HistoricoService(_db);
            EstilizarDataGridView(dgvDados);
            PopularDGV();
            cmbFiltro.SelectedIndex = 0;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal menuPrincipal = new frmMenuPrincipal(_db);
            menuPrincipal.Show();
            this.Close();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            var respota = MessageBox.Show("Tem certeza que deseja excluir o item selecionado?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respota == DialogResult.Yes)
            {
                ValidarExclusao();
                PopularDGV();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            ValidarSelecao();
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            PopularDGV();
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopularDGV();
        }

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            GerarRelatorio();
        }

        #endregion
        #region Métodos
        private void PopularDGV()
        {
            string pesquia = txtPesquisa.Text;

            if (cmbFiltro.SelectedIndex == 0)
                dgvDados.DataSource = _historicoService.RetonarHistoricoMensal(Properties.Settings.Default.Id, pesquia);
            else
                dgvDados.DataSource = _historicoService.RetonarHistorico(Properties.Settings.Default.Id, pesquia);


            dgvDados.Columns["Id"].Visible = false;
            dgvDados.Columns["UsuarioId"].Visible = false;
        }

        private void GerarRelatorio()
        {
            string pesquia = txtPesquisa.Text;

            if (cmbFiltro.SelectedIndex == 0)
                relatorioGeral.GerarRelatorioCashFlow(_historicoService.RetonarHistoricoMensal(Properties.Settings.Default.Id, pesquia), cmbFiltro.Text);
            else
                relatorioGeral.GerarRelatorioCashFlow(_historicoService.RetonarHistorico(Properties.Settings.Default.Id, pesquia), cmbFiltro.Text);
        }

        private void EstilizarDataGridView(DataGridView dgv)
        {
            // Configurações gerais
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.FromArgb(14, 27, 46); // #0E1B2E
            dgv.GridColor = Color.FromArgb(20, 37, 61);       // #14253D

            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;

            // Fonte (opcional mas recomendado)
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Header
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 37, 61); // #14253D
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(245, 247, 250); // #F5F7FA
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 37, 61);

            dgv.ColumnHeadersHeight = 45;

            // Células
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(18, 35, 58); // #12233A
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(245, 247, 250);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 209, 167); // Verde #3ED1A7
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Linhas alternadas
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(14, 27, 46); // #0E1B2E

            // Altura das linhas
            dgv.RowTemplate.Height = 38;

            // Bordas das células
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Hover suave (opcional, mas chique)
            dgv.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        Color.FromArgb(242, 183, 5); // Dourado #F2B705
            };

            dgv.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        e.RowIndex % 2 == 0
                        ? Color.FromArgb(18, 35, 58)
                        : Color.FromArgb(14, 27, 46);
                }
            };
        }

        private void MensagemErro(string mensagem)
        {
            Notificacao.BalloonTipTitle = "Erro";
            Notificacao.BalloonTipText = mensagem;
            Notificacao.BalloonTipIcon = ToolTipIcon.Error;

            Notificacao.ShowBalloonTip(3000);
        }

        private void ValidarSelecao()
        {
            if (dgvDados.SelectedRows.Count > 0)
            {
                HistoricoModel historicoModel = (HistoricoModel)dgvDados.SelectedRows[0].DataBoundItem;
                frmInserirNovosValores frmInserirNovosValores = new frmInserirNovosValores(_db, historicoModel);
                frmInserirNovosValores.Show();
                this.Close();
            }
            else
                MensagemErro("Por favor, selecione uma linha para editar.");
        }

        private void ValidarExclusao()
        {
            if (dgvDados.SelectedRows.Count > 0)
            {
                HistoricoModel historicoModel = (HistoricoModel)dgvDados.SelectedRows[0].DataBoundItem;
                _historicoService.DeletarHistorico(historicoModel);
            }
            else
                MensagemErro("Por favor, selecione uma linha para editar.");
        }

        #endregion



        
    }
}
