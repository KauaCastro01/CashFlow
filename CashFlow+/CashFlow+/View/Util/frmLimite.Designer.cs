namespace CashFlow_.View.Util
{
    partial class frmLimite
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLimite));
            label1 = new Label();
            label4 = new Label();
            txtFatura = new TextBox();
            label2 = new Label();
            txtVoucher = new TextBox();
            btnSair = new Button();
            btnSalvar = new Button();
            Notificacao = new NotifyIcon(components);
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(144, 10);
            label1.Name = "label1";
            label1.Size = new Size(100, 35);
            label1.TabIndex = 14;
            label1.Text = "Limites";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(100, 68);
            label4.Name = "label4";
            label4.Size = new Size(145, 30);
            label4.TabIndex = 19;
            label4.Text = "Limite fatura:";
            // 
            // txtFatura
            // 
            txtFatura.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFatura.Location = new Point(100, 100);
            txtFatura.MaxLength = 9;
            txtFatura.Name = "txtFatura";
            txtFatura.PlaceholderText = "Ex: 150,00";
            txtFatura.Size = new Size(200, 34);
            txtFatura.TabIndex = 18;
            txtFatura.KeyPress += txtFatura_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(100, 138);
            label2.Name = "label2";
            label2.Size = new Size(167, 30);
            label2.TabIndex = 21;
            label2.Text = "Limite voucher:";
            // 
            // txtVoucher
            // 
            txtVoucher.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVoucher.Location = new Point(100, 170);
            txtVoucher.MaxLength = 9;
            txtVoucher.Name = "txtVoucher";
            txtVoucher.PlaceholderText = "Ex: 150,00";
            txtVoucher.Size = new Size(200, 34);
            txtVoucher.TabIndex = 20;
            txtVoucher.KeyPress += txtFatura_KeyPress;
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
            btnSair.Location = new Point(110, 280);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(180, 55);
            btnSair.TabIndex = 23;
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
            btnSalvar.Location = new Point(110, 220);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(180, 55);
            btnSalvar.TabIndex = 22;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // Notificacao
            // 
            Notificacao.Icon = (Icon)resources.GetObject("Notificacao.Icon");
            Notificacao.Text = "Notificacao";
            Notificacao.Visible = true;
            // 
            // frmLimite
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 30, 61);
            ClientSize = new Size(400, 373);
            Controls.Add(btnSair);
            Controls.Add(btnSalvar);
            Controls.Add(label2);
            Controls.Add(txtVoucher);
            Controls.Add(label4);
            Controls.Add(txtFatura);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmLimite";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashFlow+";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label4;
        private TextBox txtFatura;
        private Label label2;
        private TextBox txtVoucher;
        private Button btnSair;
        private Button btnSalvar;
        private NotifyIcon Notificacao;
    }
}