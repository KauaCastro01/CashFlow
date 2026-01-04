namespace CashFlow_
{
    partial class frmConfig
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConfig));
            label1 = new Label();
            cBoxCartao = new CheckBox();
            btnSalvar = new Button();
            btnSair = new Button();
            btnAvaliação = new Button();
            btnAlterarConta = new Button();
            btnAlterarSenha = new Button();
            cBoxVoucher = new CheckBox();
            btnLimites = new Button();
            Notificacao = new NotifyIcon(components);
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(68, 10);
            label1.Name = "label1";
            label1.Size = new Size(264, 50);
            label1.TabIndex = 2;
            label1.Text = "Configurações";
            // 
            // cBoxCartao
            // 
            cBoxCartao.AutoSize = true;
            cBoxCartao.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cBoxCartao.ForeColor = Color.White;
            cBoxCartao.Location = new Point(30, 70);
            cBoxCartao.Name = "cBoxCartao";
            cBoxCartao.Size = new Size(238, 29);
            cBoxCartao.TabIndex = 3;
            cBoxCartao.Text = "Ativar Cartão De Crédito";
            cBoxCartao.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(43, 217, 197);
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.Image = (Image)resources.GetObject("btnSalvar.Image");
            btnSalvar.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalvar.Location = new Point(85, 370);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(230, 55);
            btnSalvar.TabIndex = 1;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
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
            btnSair.Location = new Point(85, 430);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(230, 55);
            btnSair.TabIndex = 3;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // btnAvaliação
            // 
            btnAvaliação.BackColor = Color.FromArgb(244, 181, 68);
            btnAvaliação.FlatAppearance.BorderSize = 0;
            btnAvaliação.FlatStyle = FlatStyle.Flat;
            btnAvaliação.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAvaliação.Image = (Image)resources.GetObject("btnAvaliação.Image");
            btnAvaliação.ImageAlign = ContentAlignment.MiddleLeft;
            btnAvaliação.Location = new Point(85, 310);
            btnAvaliação.Name = "btnAvaliação";
            btnAvaliação.Size = new Size(230, 55);
            btnAvaliação.TabIndex = 13;
            btnAvaliação.Text = "Avaliação";
            btnAvaliação.UseVisualStyleBackColor = false;
            btnAvaliação.Click += btnAvaliação_Click;
            // 
            // btnAlterarConta
            // 
            btnAlterarConta.BackColor = Color.FromArgb(244, 181, 68);
            btnAlterarConta.FlatAppearance.BorderSize = 0;
            btnAlterarConta.FlatStyle = FlatStyle.Flat;
            btnAlterarConta.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlterarConta.Image = (Image)resources.GetObject("btnAlterarConta.Image");
            btnAlterarConta.ImageAlign = ContentAlignment.MiddleLeft;
            btnAlterarConta.Location = new Point(85, 250);
            btnAlterarConta.Name = "btnAlterarConta";
            btnAlterarConta.Size = new Size(230, 55);
            btnAlterarConta.TabIndex = 14;
            btnAlterarConta.Text = "Alterar Conta";
            btnAlterarConta.UseVisualStyleBackColor = false;
            btnAlterarConta.Click += btnAlterarConta_Click;
            // 
            // btnAlterarSenha
            // 
            btnAlterarSenha.BackColor = Color.FromArgb(244, 181, 68);
            btnAlterarSenha.FlatAppearance.BorderSize = 0;
            btnAlterarSenha.FlatStyle = FlatStyle.Flat;
            btnAlterarSenha.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlterarSenha.Image = (Image)resources.GetObject("btnAlterarSenha.Image");
            btnAlterarSenha.ImageAlign = ContentAlignment.MiddleLeft;
            btnAlterarSenha.Location = new Point(85, 130);
            btnAlterarSenha.Name = "btnAlterarSenha";
            btnAlterarSenha.Size = new Size(230, 55);
            btnAlterarSenha.TabIndex = 15;
            btnAlterarSenha.Text = "Alterar Senha";
            btnAlterarSenha.UseVisualStyleBackColor = false;
            btnAlterarSenha.Click += btnAlterarSenha_Click;
            // 
            // cBoxVoucher
            // 
            cBoxVoucher.AutoSize = true;
            cBoxVoucher.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cBoxVoucher.ForeColor = Color.White;
            cBoxVoucher.Location = new Point(30, 100);
            cBoxVoucher.Name = "cBoxVoucher";
            cBoxVoucher.Size = new Size(156, 29);
            cBoxVoucher.TabIndex = 16;
            cBoxVoucher.Text = "Ativar Voucher";
            cBoxVoucher.UseVisualStyleBackColor = true;
            // 
            // btnLimites
            // 
            btnLimites.BackColor = Color.FromArgb(244, 181, 68);
            btnLimites.FlatAppearance.BorderSize = 0;
            btnLimites.FlatStyle = FlatStyle.Flat;
            btnLimites.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimites.Image = (Image)resources.GetObject("btnLimites.Image");
            btnLimites.ImageAlign = ContentAlignment.MiddleLeft;
            btnLimites.Location = new Point(85, 190);
            btnLimites.Name = "btnLimites";
            btnLimites.Size = new Size(230, 55);
            btnLimites.TabIndex = 17;
            btnLimites.Text = "Limites";
            btnLimites.UseVisualStyleBackColor = false;
            btnLimites.Click += btnLimites_Click;
            // 
            // Notificacao
            // 
            Notificacao.Icon = (Icon)resources.GetObject("Notificacao.Icon");
            Notificacao.Text = "Notificacao";
            Notificacao.Visible = true;
            // 
            // frmConfig
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 30, 61);
            ClientSize = new Size(400, 533);
            Controls.Add(btnLimites);
            Controls.Add(cBoxVoucher);
            Controls.Add(btnAlterarSenha);
            Controls.Add(btnAlterarConta);
            Controls.Add(btnAvaliação);
            Controls.Add(btnSalvar);
            Controls.Add(btnSair);
            Controls.Add(cBoxCartao);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmConfig";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashFlow+";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private CheckBox cBoxCartao;
        private Button btnSalvar;
        private Button btnSair;
        private Button btnAvaliação;
        private Button btnAlterarConta;
        private Button btnAlterarSenha;
        private CheckBox cBoxVoucher;
        private Button btnLimites;
        private NotifyIcon Notificacao;
    }
}