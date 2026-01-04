namespace CashFlow_.Forms
{
    partial class frmAlterarSenha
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAlterarSenha));
            panel1 = new Panel();
            btnAlterarSenha = new Button();
            btnSair = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtSenhaNovamente = new TextBox();
            cBoxMostarSenha = new CheckBox();
            txtSenhaNova = new TextBox();
            txtSenhaAtual = new TextBox();
            label1 = new Label();
            Notificacao = new NotifyIcon(components);
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAlterarSenha);
            panel1.Controls.Add(btnSair);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSenhaNovamente);
            panel1.Controls.Add(cBoxMostarSenha);
            panel1.Controls.Add(txtSenhaNova);
            panel1.Controls.Add(txtSenhaAtual);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 453);
            panel1.TabIndex = 2;
            // 
            // btnAlterarSenha
            // 
            btnAlterarSenha.BackColor = Color.FromArgb(43, 217, 197);
            btnAlterarSenha.FlatAppearance.BorderSize = 0;
            btnAlterarSenha.FlatStyle = FlatStyle.Flat;
            btnAlterarSenha.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlterarSenha.Image = (Image)resources.GetObject("btnAlterarSenha.Image");
            btnAlterarSenha.ImageAlign = ContentAlignment.MiddleLeft;
            btnAlterarSenha.Location = new Point(90, 310);
            btnAlterarSenha.Name = "btnAlterarSenha";
            btnAlterarSenha.Size = new Size(220, 55);
            btnAlterarSenha.TabIndex = 17;
            btnAlterarSenha.Text = "Alterar Senha";
            btnAlterarSenha.UseVisualStyleBackColor = false;
            btnAlterarSenha.Click += btnAlterarSenha_Click;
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
            btnSair.Location = new Point(90, 370);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(220, 55);
            btnSair.TabIndex = 18;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(100, 210);
            label4.Name = "label4";
            label4.Size = new Size(191, 31);
            label4.TabIndex = 16;
            label4.Text = "Confirmar senha:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(100, 138);
            label3.Name = "label3";
            label3.Size = new Size(145, 31);
            label3.TabIndex = 15;
            label3.Text = "Senha Nova:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(100, 68);
            label2.Name = "label2";
            label2.Size = new Size(143, 31);
            label2.TabIndex = 14;
            label2.Text = "Senha Atual:";
            // 
            // txtSenhaNovamente
            // 
            txtSenhaNovamente.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenhaNovamente.Location = new Point(100, 240);
            txtSenhaNovamente.MaxLength = 30;
            txtSenhaNovamente.Name = "txtSenhaNovamente";
            txtSenhaNovamente.PlaceholderText = "Repita a senha";
            txtSenhaNovamente.Size = new Size(200, 34);
            txtSenhaNovamente.TabIndex = 13;
            txtSenhaNovamente.UseSystemPasswordChar = true;
            // 
            // cBoxMostarSenha
            // 
            cBoxMostarSenha.AutoSize = true;
            cBoxMostarSenha.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cBoxMostarSenha.ForeColor = Color.FromArgb(176, 184, 193);
            cBoxMostarSenha.Location = new Point(127, 280);
            cBoxMostarSenha.Name = "cBoxMostarSenha";
            cBoxMostarSenha.Size = new Size(146, 29);
            cBoxMostarSenha.TabIndex = 11;
            cBoxMostarSenha.Text = "Mostar senha";
            cBoxMostarSenha.UseVisualStyleBackColor = true;
            cBoxMostarSenha.CheckedChanged += cBoxMostarSenha_CheckedChanged;
            // 
            // txtSenhaNova
            // 
            txtSenhaNova.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenhaNova.Location = new Point(100, 170);
            txtSenhaNova.MaxLength = 30;
            txtSenhaNova.Name = "txtSenhaNova";
            txtSenhaNova.PlaceholderText = "Digite sua nova senha";
            txtSenhaNova.Size = new Size(200, 34);
            txtSenhaNova.TabIndex = 10;
            txtSenhaNova.UseSystemPasswordChar = true;
            // 
            // txtSenhaAtual
            // 
            txtSenhaAtual.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenhaAtual.Location = new Point(100, 100);
            txtSenhaAtual.MaxLength = 40;
            txtSenhaAtual.Name = "txtSenhaAtual";
            txtSenhaAtual.PlaceholderText = "Digite sua senha atual";
            txtSenhaAtual.Size = new Size(200, 34);
            txtSenhaAtual.TabIndex = 8;
            txtSenhaAtual.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(104, 10);
            label1.Name = "label1";
            label1.Size = new Size(192, 38);
            label1.TabIndex = 6;
            label1.Text = "Alterar senha";
            // 
            // Notificacao
            // 
            Notificacao.Icon = (Icon)resources.GetObject("Notificacao.Icon");
            Notificacao.Text = "Notificacao";
            Notificacao.Visible = true;
            // 
            // frmAlterarSenha
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 30, 61);
            ClientSize = new Size(400, 453);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmAlterarSenha";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashFlow+";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtSenhaNovamente;
        private CheckBox cBoxMostarSenha;
        private TextBox txtSenhaNova;
        private TextBox txtSenhaAtual;
        private Label label1;
        private Button btnAlterarSenha;
        private Button btnSair;
        private NotifyIcon Notificacao;
    }
}