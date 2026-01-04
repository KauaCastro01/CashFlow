namespace CashFlow_
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            panel1 = new Panel();
            btnEntrar = new Button();
            label3 = new Label();
            btnSair = new Button();
            label2 = new Label();
            cBoxLembrarDeMim = new CheckBox();
            cBoxMostarSenha = new CheckBox();
            txtSenha = new TextBox();
            txtUsuario = new TextBox();
            label1 = new Label();
            Notificacao = new NotifyIcon(components);
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnEntrar);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnSair);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(cBoxLembrarDeMim);
            panel1.Controls.Add(cBoxMostarSenha);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 441);
            panel1.TabIndex = 0;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(43, 217, 197);
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Image = (Image)resources.GetObject("btnEntrar.Image");
            btnEntrar.ImageAlign = ContentAlignment.MiddleLeft;
            btnEntrar.Location = new Point(110, 280);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(180, 55);
            btnEntrar.TabIndex = 1;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(100, 138);
            label3.Name = "label3";
            label3.Size = new Size(83, 31);
            label3.TabIndex = 15;
            label3.Text = "Senha:";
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
            btnSair.Location = new Point(110, 340);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(180, 55);
            btnSair.TabIndex = 3;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(100, 68);
            label2.Name = "label2";
            label2.Size = new Size(100, 31);
            label2.TabIndex = 14;
            label2.Text = "Usuário:";
            // 
            // cBoxLembrarDeMim
            // 
            cBoxLembrarDeMim.AutoSize = true;
            cBoxLembrarDeMim.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            cBoxLembrarDeMim.ForeColor = Color.FromArgb(176, 184, 193);
            cBoxLembrarDeMim.Location = new Point(101, 240);
            cBoxLembrarDeMim.Name = "cBoxLembrarDeMim";
            cBoxLembrarDeMim.Size = new Size(198, 29);
            cBoxLembrarDeMim.TabIndex = 13;
            cBoxLembrarDeMim.Text = "Manter sessão ativa";
            cBoxLembrarDeMim.UseVisualStyleBackColor = true;
            cBoxLembrarDeMim.CheckedChanged += cBoxLembrarDeMim_CheckedChanged;
            // 
            // cBoxMostarSenha
            // 
            cBoxMostarSenha.AutoSize = true;
            cBoxMostarSenha.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cBoxMostarSenha.ForeColor = Color.FromArgb(176, 184, 193);
            cBoxMostarSenha.Location = new Point(127, 210);
            cBoxMostarSenha.Name = "cBoxMostarSenha";
            cBoxMostarSenha.Size = new Size(146, 29);
            cBoxMostarSenha.TabIndex = 11;
            cBoxMostarSenha.Text = "Mostar senha";
            cBoxMostarSenha.UseVisualStyleBackColor = true;
            cBoxMostarSenha.CheckedChanged += cBoxMostarSenha_CheckedChanged;
            // 
            // txtSenha
            // 
            txtSenha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(100, 170);
            txtSenha.MaxLength = 30;
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Digite sua senha";
            txtSenha.Size = new Size(200, 34);
            txtSenha.TabIndex = 10;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsuario.Location = new Point(100, 100);
            txtUsuario.MaxLength = 40;
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Digite seu usuário";
            txtUsuario.Size = new Size(200, 34);
            txtUsuario.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(81, 10);
            label1.Name = "label1";
            label1.Size = new Size(237, 38);
            label1.TabIndex = 6;
            label1.Text = "Acesse sua conta";
            // 
            // Notificacao
            // 
            Notificacao.Icon = (Icon)resources.GetObject("Notificacao.Icon");
            Notificacao.Text = "Notificacao";
            Notificacao.Visible = true;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 30, 61);
            ClientSize = new Size(400, 441);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashFlow+";
            Load += frmLogin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private CheckBox cBoxMostarSenha;
        private TextBox txtSenha;
        private TextBox txtUsuario;
        private Label label1;
        private Button btnEntrar;
        private Button btnSair;
        private CheckBox cBoxLembrarDeMim;
        private Label label2;
        private Label label3;
        private NotifyIcon Notificacao;
    }
}