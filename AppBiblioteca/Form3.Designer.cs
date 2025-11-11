
namespace AppBiblioteca
{
    partial class Form3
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            pnlDados = new Guna.UI2.WinForms.Guna2Panel();
            btnGerar = new System.Windows.Forms.Button();
            txtCpfLeitor = new Guna.UI2.WinForms.Guna2TextBox();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            txtNomeLeitor = new Guna.UI2.WinForms.Guna2TextBox();
            btnCadastrar = new System.Windows.Forms.Button();
            txtEmailLeitor = new Guna.UI2.WinForms.Guna2TextBox();
            btnExcluir = new System.Windows.Forms.Button();
            txtCelLeitor = new Guna.UI2.WinForms.Guna2TextBox();
            btnLimpar = new System.Windows.Forms.Button();
            pnlPrincipal = new Guna.UI2.WinForms.Guna2Panel();
            dgvLeitores = new Guna.UI2.WinForms.Guna2DataGridView();
            pnlDados.SuspendLayout();
            pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLeitores).BeginInit();
            SuspendLayout();
            // 
            // pnlDados
            // 
            pnlDados.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            pnlDados.Controls.Add(btnGerar);
            pnlDados.Controls.Add(txtCpfLeitor);
            pnlDados.Controls.Add(label4);
            pnlDados.Controls.Add(label3);
            pnlDados.Controls.Add(label2);
            pnlDados.Controls.Add(label1);
            pnlDados.Controls.Add(txtNomeLeitor);
            pnlDados.Controls.Add(btnCadastrar);
            pnlDados.Controls.Add(txtEmailLeitor);
            pnlDados.Controls.Add(btnExcluir);
            pnlDados.Controls.Add(txtCelLeitor);
            pnlDados.Controls.Add(btnLimpar);
            pnlDados.CustomizableEdges = customizableEdges9;
            pnlDados.Dock = System.Windows.Forms.DockStyle.Left;
            pnlDados.Location = new System.Drawing.Point(0, 0);
            pnlDados.Name = "pnlDados";
            pnlDados.ShadowDecoration.CustomizableEdges = customizableEdges10;
            pnlDados.Size = new System.Drawing.Size(214, 450);
            pnlDados.TabIndex = 8;
            // 
            // btnGerar
            // 
            btnGerar.Location = new System.Drawing.Point(51, 408);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new System.Drawing.Size(112, 34);
            btnGerar.TabIndex = 12;
            btnGerar.Text = "Gerar PDF";
            btnGerar.UseVisualStyleBackColor = true;
            btnGerar.Click += btnGerar_Click;
            // 
            // txtCpfLeitor
            // 
            txtCpfLeitor.BorderRadius = 4;
            txtCpfLeitor.BorderThickness = 0;
            txtCpfLeitor.CustomizableEdges = customizableEdges1;
            txtCpfLeitor.DefaultText = "";
            txtCpfLeitor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtCpfLeitor.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtCpfLeitor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtCpfLeitor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtCpfLeitor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtCpfLeitor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtCpfLeitor.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtCpfLeitor.Location = new System.Drawing.Point(8, 74);
            txtCpfLeitor.Name = "txtCpfLeitor";
            txtCpfLeitor.PasswordChar = '\0';
            txtCpfLeitor.PlaceholderText = "1234567890XX";
            txtCpfLeitor.SelectedText = "";
            txtCpfLeitor.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtCpfLeitor.Size = new System.Drawing.Size(200, 36);
            txtCpfLeitor.TabIndex = 11;
            txtCpfLeitor.TextChanged += txtCpfLeitor_TextChanged;
            txtCpfLeitor.KeyPress += txtCpfLeitor_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = System.Drawing.Color.Transparent;
            label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label4.ForeColor = System.Drawing.Color.AliceBlue;
            label4.Location = new System.Drawing.Point(8, 56);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(27, 15);
            label4.TabIndex = 10;
            label4.Text = "CPF";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.Color.Transparent;
            label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label3.ForeColor = System.Drawing.Color.AliceBlue;
            label3.Location = new System.Drawing.Point(8, 244);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(51, 15);
            label3.TabIndex = 9;
            label3.Text = "Número";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label2.ForeColor = System.Drawing.Color.AliceBlue;
            label2.Location = new System.Drawing.Point(8, 181);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(41, 15);
            label2.TabIndex = 8;
            label2.Text = "E-mail";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.Color.Transparent;
            label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label1.ForeColor = System.Drawing.Color.AliceBlue;
            label1.Location = new System.Drawing.Point(8, 119);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(40, 15);
            label1.TabIndex = 7;
            label1.Text = "Nome";
            // 
            // txtNomeLeitor
            // 
            txtNomeLeitor.BorderRadius = 4;
            txtNomeLeitor.BorderThickness = 0;
            txtNomeLeitor.CustomizableEdges = customizableEdges3;
            txtNomeLeitor.DefaultText = "";
            txtNomeLeitor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtNomeLeitor.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtNomeLeitor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtNomeLeitor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtNomeLeitor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtNomeLeitor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtNomeLeitor.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtNomeLeitor.Location = new System.Drawing.Point(8, 137);
            txtNomeLeitor.Name = "txtNomeLeitor";
            txtNomeLeitor.PasswordChar = '\0';
            txtNomeLeitor.PlaceholderText = "Nome do Leitor";
            txtNomeLeitor.SelectedText = "";
            txtNomeLeitor.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtNomeLeitor.Size = new System.Drawing.Size(200, 36);
            txtNomeLeitor.TabIndex = 0;
            txtNomeLeitor.TextChanged += txtNomeLeitor_TextChanged;
            txtNomeLeitor.KeyPress += txtNomeLeitor_KeyPress;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new System.Drawing.Point(7, 368);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new System.Drawing.Size(200, 34);
            btnCadastrar.TabIndex = 6;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // txtEmailLeitor
            // 
            txtEmailLeitor.BorderRadius = 4;
            txtEmailLeitor.BorderThickness = 0;
            txtEmailLeitor.CustomizableEdges = customizableEdges5;
            txtEmailLeitor.DefaultText = "";
            txtEmailLeitor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtEmailLeitor.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtEmailLeitor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtEmailLeitor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtEmailLeitor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtEmailLeitor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtEmailLeitor.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtEmailLeitor.Location = new System.Drawing.Point(8, 199);
            txtEmailLeitor.Name = "txtEmailLeitor";
            txtEmailLeitor.PasswordChar = '\0';
            txtEmailLeitor.PlaceholderText = "leitor@email.com";
            txtEmailLeitor.SelectedText = "";
            txtEmailLeitor.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtEmailLeitor.Size = new System.Drawing.Size(200, 36);
            txtEmailLeitor.TabIndex = 1;
            txtEmailLeitor.TextChanged += txtEmailLeitor_TextChanged;
            txtEmailLeitor.KeyPress += txtEmailLeitor_KeyPress;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new System.Drawing.Point(108, 328);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new System.Drawing.Size(99, 34);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // txtCelLeitor
            // 
            txtCelLeitor.BorderRadius = 4;
            txtCelLeitor.BorderThickness = 0;
            txtCelLeitor.CustomizableEdges = customizableEdges7;
            txtCelLeitor.DefaultText = "";
            txtCelLeitor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtCelLeitor.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtCelLeitor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtCelLeitor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtCelLeitor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtCelLeitor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtCelLeitor.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtCelLeitor.Location = new System.Drawing.Point(8, 262);
            txtCelLeitor.Name = "txtCelLeitor";
            txtCelLeitor.PasswordChar = '\0';
            txtCelLeitor.PlaceholderText = "1912345678";
            txtCelLeitor.SelectedText = "";
            txtCelLeitor.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtCelLeitor.Size = new System.Drawing.Size(200, 36);
            txtCelLeitor.TabIndex = 2;
            txtCelLeitor.TextChanged += txtCelLeitor_TextChanged;
            txtCelLeitor.KeyPress += txtCelLeitor_KeyPress;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new System.Drawing.Point(7, 328);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new System.Drawing.Size(95, 34);
            btnLimpar.TabIndex = 4;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.Controls.Add(dgvLeitores);
            pnlPrincipal.CustomizableEdges = customizableEdges11;
            pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlPrincipal.Location = new System.Drawing.Point(214, 0);
            pnlPrincipal.Name = "pnlPrincipal";
            pnlPrincipal.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pnlPrincipal.Size = new System.Drawing.Size(586, 450);
            pnlPrincipal.TabIndex = 9;
            // 
            // dgvLeitores
            // 
            dgvLeitores.AllowUserToAddRows = false;
            dgvLeitores.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dgvLeitores.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(69, 42, 17);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(186, 157, 110);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvLeitores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLeitores.ColumnHeadersHeight = 22;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvLeitores.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLeitores.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvLeitores.GridColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dgvLeitores.Location = new System.Drawing.Point(0, 0);
            dgvLeitores.Name = "dgvLeitores";
            dgvLeitores.ReadOnly = true;
            dgvLeitores.RowHeadersVisible = false;
            dgvLeitores.RowTemplate.Height = 25;
            dgvLeitores.Size = new System.Drawing.Size(586, 450);
            dgvLeitores.TabIndex = 0;
            dgvLeitores.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            dgvLeitores.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvLeitores.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            dgvLeitores.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            dgvLeitores.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            dgvLeitores.ThemeStyle.BackColor = System.Drawing.Color.White;
            dgvLeitores.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dgvLeitores.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(100, 88, 255);
            dgvLeitores.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvLeitores.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvLeitores.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvLeitores.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLeitores.ThemeStyle.HeaderStyle.Height = 22;
            dgvLeitores.ThemeStyle.ReadOnly = true;
            dgvLeitores.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            dgvLeitores.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLeitores.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvLeitores.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dgvLeitores.ThemeStyle.RowsStyle.Height = 25;
            dgvLeitores.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(231, 229, 255);
            dgvLeitores.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dgvLeitores.CellContentClick += dgvLeitores_CellContentClick;
            // 
            // Form3
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(0, 60, 90);
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(pnlPrincipal);
            Controls.Add(pnlDados);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            pnlDados.ResumeLayout(false);
            pnlDados.PerformLayout();
            pnlPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLeitores).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlDados;
        private Guna.UI2.WinForms.Guna2TextBox txtNomeLeitor;
        private System.Windows.Forms.Button btnCadastrar;
        private Guna.UI2.WinForms.Guna2TextBox txtEmailLeitor;
        private System.Windows.Forms.Button btnExcluir;
        private Guna.UI2.WinForms.Guna2TextBox txtCelLeitor;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Panel pnlPrincipal;
        private Guna.UI2.WinForms.Guna2DataGridView dgvLeitores;
        private Guna.UI2.WinForms.Guna2TextBox txtCpfLeitor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnGerar;
    }
}