namespace CashFlow_
{
    partial class frmCadastro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadastro));
            panel1 = new Panel();
            label5 = new Label();
            txtBoxUsuario = new TextBox();
            btnEntrar = new Button();
            label4 = new Label();
            btnSair = new Button();
            label3 = new Label();
            label2 = new Label();
            txtSenhaNovamente = new TextBox();
            cBoxMostarSenha = new CheckBox();
            txtSenha = new TextBox();
            txtNome = new TextBox();
            label1 = new Label();
            Notificacao = new NotifyIcon(components);
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtBoxUsuario);
            panel1.Controls.Add(btnEntrar);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnSair);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSenhaNovamente);
            panel1.Controls.Add(cBoxMostarSenha);
            panel1.Controls.Add(txtSenha);
            panel1.Controls.Add(txtNome);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 533);
            panel1.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(85, 138);
            label5.Name = "label5";
            label5.Size = new Size(100, 31);
            label5.TabIndex = 18;
            label5.Text = "Usuário:";
            // 
            // txtBoxUsuario
            // 
            txtBoxUsuario.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBoxUsuario.Location = new Point(85, 170);
            txtBoxUsuario.MaxLength = 40;
            txtBoxUsuario.Name = "txtBoxUsuario";
            txtBoxUsuario.PlaceholderText = "Digite seu usuário";
            txtBoxUsuario.Size = new Size(220, 34);
            txtBoxUsuario.TabIndex = 17;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(43, 217, 197);
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Image = (Image)resources.GetObject("btnEntrar.Image");
            btnEntrar.ImageAlign = ContentAlignment.MiddleLeft;
            btnEntrar.Location = new Point(110, 380);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(180, 55);
            btnEntrar.TabIndex = 1;
            btnEntrar.Text = "Cadastrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(85, 278);
            label4.Name = "label4";
            label4.Size = new Size(191, 31);
            label4.TabIndex = 16;
            label4.Text = "Confirmar senha:";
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
            btnSair.Location = new Point(110, 440);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(180, 55);
            btnSair.TabIndex = 3;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(85, 208);
            label3.Name = "label3";
            label3.Size = new Size(83, 31);
            label3.TabIndex = 15;
            label3.Text = "Senha:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(85, 68);
            label2.Name = "label2";
            label2.Size = new Size(189, 31);
            label2.TabIndex = 14;
            label2.Text = "Nome completo:";
            // 
            // txtSenhaNovamente
            // 
            txtSenhaNovamente.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenhaNovamente.Location = new Point(85, 310);
            txtSenhaNovamente.MaxLength = 30;
            txtSenhaNovamente.Name = "txtSenhaNovamente";
            txtSenhaNovamente.PlaceholderText = "Repita a senha";
            txtSenhaNovamente.Size = new Size(220, 34);
            txtSenhaNovamente.TabIndex = 13;
            txtSenhaNovamente.UseSystemPasswordChar = true;
            // 
            // cBoxMostarSenha
            // 
            cBoxMostarSenha.AutoSize = true;
            cBoxMostarSenha.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cBoxMostarSenha.ForeColor = Color.FromArgb(176, 184, 193);
            cBoxMostarSenha.Location = new Point(127, 350);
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
            txtSenha.Location = new Point(85, 240);
            txtSenha.MaxLength = 30;
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Digite sua senha";
            txtSenha.Size = new Size(220, 34);
            txtSenha.TabIndex = 10;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(85, 100);
            txtNome.MaxLength = 40;
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Digite seu nome";
            txtNome.Size = new Size(220, 34);
            txtNome.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(120, 10);
            label1.Name = "label1";
            label1.Size = new Size(160, 38);
            label1.TabIndex = 6;
            label1.Text = "Criar conta";
            // 
            // Notificacao
            // 
            Notificacao.Icon = (Icon)resources.GetObject("Notificacao.Icon");
            Notificacao.Text = "Notificacao";
            Notificacao.Visible = true;
            // 
            // frmCadastro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 30, 61);
            ClientSize = new Size(400, 533);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmCadastro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashFlow+";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtSenhaNovamente;
        private Button btnEntrar;
        private Button btnSair;
        private CheckBox cBoxMostarSenha;
        private TextBox txtSenha;
        private TextBox txtNome;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtBoxUsuario;
        private NotifyIcon Notificacao;
    }
}