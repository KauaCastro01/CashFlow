namespace CashFlow_
{
    partial class frmInserirNovosValores
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInserirNovosValores));
            panel1 = new Panel();
            btnSair = new Button();
            btnSalvar = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtValor = new TextBox();
            txtTitulo = new TextBox();
            cmbOpcao = new ComboBox();
            Notificacao = new NotifyIcon(components);
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(15, 30, 61);
            panel1.Controls.Add(btnSair);
            panel1.Controls.Add(btnSalvar);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtValor);
            panel1.Controls.Add(txtTitulo);
            panel1.Controls.Add(cmbOpcao);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 453);
            panel1.TabIndex = 3;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(231, 76, 60);
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Black;
            btnSair.Image = (Image)resources.GetObject("btnSair.Image");
            btnSair.ImageAlign = ContentAlignment.MiddleLeft;
            btnSair.Location = new Point(110, 350);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(180, 55);
            btnSair.TabIndex = 3;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(43, 217, 197);
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.Image = (Image)resources.GetObject("btnSalvar.Image");
            btnSalvar.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalvar.Location = new Point(110, 290);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(180, 55);
            btnSalvar.TabIndex = 1;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(100, 210);
            label4.Name = "label4";
            label4.Size = new Size(114, 30);
            label4.TabIndex = 17;
            label4.Text = "Valor (R$):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Location = new Point(100, 138);
            label3.Name = "label3";
            label3.Size = new Size(113, 30);
            label3.TabIndex = 16;
            label3.Text = "Descrição:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(100, 68);
            label2.Name = "label2";
            label2.Size = new Size(229, 30);
            label2.TabIndex = 15;
            label2.Text = "Forma de Pagamento:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(59, 10);
            label1.Name = "label1";
            label1.Size = new Size(282, 35);
            label1.TabIndex = 13;
            label1.Text = "Novo Gasto ou Receita";
            // 
            // txtValor
            // 
            txtValor.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtValor.Location = new Point(100, 240);
            txtValor.MaxLength = 9;
            txtValor.Name = "txtValor";
            txtValor.PlaceholderText = "Ex: 150,00";
            txtValor.Size = new Size(200, 34);
            txtValor.TabIndex = 12;
            txtValor.KeyPress += txtSenha_KeyPress;
            // 
            // txtTitulo
            // 
            txtTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTitulo.Location = new Point(100, 170);
            txtTitulo.MaxLength = 40;
            txtTitulo.Name = "txtTitulo";
            txtTitulo.PlaceholderText = "Ex: Aluguel, Venda de produto, Internet…";
            txtTitulo.Size = new Size(200, 34);
            txtTitulo.TabIndex = 11;
            // 
            // cmbOpcao
            // 
            cmbOpcao.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOpcao.FlatStyle = FlatStyle.Flat;
            cmbOpcao.Font = new Font("Segoe UI", 12F);
            cmbOpcao.FormattingEnabled = true;
            cmbOpcao.Location = new Point(100, 100);
            cmbOpcao.Name = "cmbOpcao";
            cmbOpcao.Size = new Size(200, 36);
            cmbOpcao.TabIndex = 5;
            cmbOpcao.SelectedIndexChanged += cmbOpcao_SelectedIndexChanged;
            // 
            // Notificacao
            // 
            Notificacao.Icon = (Icon)resources.GetObject("Notificacao.Icon");
            Notificacao.Text = "Notificacao";
            Notificacao.Visible = true;
            // 
            // frmInserirNovosValores
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 453);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmInserirNovosValores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashFlow+";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtValor;
        private TextBox txtTitulo;
        private ComboBox cmbOpcao;
        private Button btnSalvar;
        private Button btnSair;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private NotifyIcon Notificacao;
    }
}