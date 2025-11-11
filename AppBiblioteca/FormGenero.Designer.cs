namespace AppBiblioteca
{
    partial class FormGenero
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            dgvGenero = new Guna.UI2.WinForms.Guna2DataGridView();
            btnLimpar = new System.Windows.Forms.Button();
            btnExcluir = new System.Windows.Forms.Button();
            txtNomeGen = new Guna.UI2.WinForms.Guna2TextBox();
            btnCadastrar = new System.Windows.Forms.Button();
            label3 = new System.Windows.Forms.Label();
            pnlDados = new Guna.UI2.WinForms.Guna2Panel();
            btnGerarPdf = new System.Windows.Forms.Button();
            guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGenero).BeginInit();
            pnlDados.SuspendLayout();
            SuspendLayout();
            // 
            // guna2Panel2
            // 
            guna2Panel2.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            guna2Panel2.Controls.Add(dgvGenero);
            guna2Panel2.CustomizableEdges = customizableEdges1;
            guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            guna2Panel2.Location = new System.Drawing.Point(214, 0);
            guna2Panel2.Name = "guna2Panel2";
            guna2Panel2.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2Panel2.Size = new System.Drawing.Size(586, 450);
            guna2Panel2.TabIndex = 10;
            // 
            // dgvGenero
            // 
            dgvGenero.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dgvGenero.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(69, 42, 17);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(186, 157, 110);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvGenero.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGenero.ColumnHeadersHeight = 22;
            dgvGenero.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvGenero.DefaultCellStyle = dataGridViewCellStyle3;
            dgvGenero.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvGenero.GridColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dgvGenero.Location = new System.Drawing.Point(0, 0);
            dgvGenero.Name = "dgvGenero";
            dgvGenero.ReadOnly = true;
            dgvGenero.RowHeadersVisible = false;
            dgvGenero.RowTemplate.Height = 25;
            dgvGenero.Size = new System.Drawing.Size(586, 450);
            dgvGenero.TabIndex = 8;
            dgvGenero.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            dgvGenero.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvGenero.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            dgvGenero.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            dgvGenero.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            dgvGenero.ThemeStyle.BackColor = System.Drawing.Color.White;
            dgvGenero.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dgvGenero.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(100, 88, 255);
            dgvGenero.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvGenero.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvGenero.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvGenero.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvGenero.ThemeStyle.HeaderStyle.Height = 22;
            dgvGenero.ThemeStyle.ReadOnly = true;
            dgvGenero.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            dgvGenero.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGenero.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvGenero.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dgvGenero.ThemeStyle.RowsStyle.Height = 25;
            dgvGenero.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(231, 229, 255);
            dgvGenero.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dgvGenero.CellContentClick += dgvGenero_CellContentClick;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = System.Drawing.Color.White;
            btnLimpar.Location = new System.Drawing.Point(7, 241);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new System.Drawing.Size(95, 34);
            btnLimpar.TabIndex = 4;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = System.Drawing.Color.White;
            btnExcluir.Location = new System.Drawing.Point(108, 241);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new System.Drawing.Size(99, 34);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // txtNomeGen
            // 
            txtNomeGen.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            txtNomeGen.BorderRadius = 4;
            txtNomeGen.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            txtNomeGen.CustomizableEdges = customizableEdges3;
            txtNomeGen.DefaultText = "";
            txtNomeGen.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtNomeGen.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtNomeGen.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtNomeGen.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtNomeGen.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtNomeGen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtNomeGen.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtNomeGen.Location = new System.Drawing.Point(7, 94);
            txtNomeGen.Name = "txtNomeGen";
            txtNomeGen.PasswordChar = '\0';
            txtNomeGen.PlaceholderText = "Nome do Gênero";
            txtNomeGen.SelectedText = "";
            txtNomeGen.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtNomeGen.Size = new System.Drawing.Size(200, 36);
            txtNomeGen.TabIndex = 1;
            txtNomeGen.KeyPress += txtNomeGen_KeyPress;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = System.Drawing.Color.White;
            btnCadastrar.Location = new System.Drawing.Point(7, 281);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new System.Drawing.Size(200, 34);
            btnCadastrar.TabIndex = 6;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = System.Drawing.Color.Transparent;
            label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label3.ForeColor = System.Drawing.Color.AliceBlue;
            label3.Location = new System.Drawing.Point(7, 76);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(45, 15);
            label3.TabIndex = 13;
            label3.Text = "Gênero";
            // 
            // pnlDados
            // 
            pnlDados.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            pnlDados.Controls.Add(btnGerarPdf);
            pnlDados.Controls.Add(label3);
            pnlDados.Controls.Add(btnCadastrar);
            pnlDados.Controls.Add(txtNomeGen);
            pnlDados.Controls.Add(btnExcluir);
            pnlDados.Controls.Add(btnLimpar);
            pnlDados.CustomizableEdges = customizableEdges5;
            pnlDados.Dock = System.Windows.Forms.DockStyle.Left;
            pnlDados.Location = new System.Drawing.Point(0, 0);
            pnlDados.Name = "pnlDados";
            pnlDados.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlDados.Size = new System.Drawing.Size(214, 450);
            pnlDados.TabIndex = 9;
            pnlDados.MouseEnter += pnlDados_MouseEnter;
            // 
            // btnGerarPdf
            // 
            btnGerarPdf.BackColor = System.Drawing.Color.White;
            btnGerarPdf.Location = new System.Drawing.Point(60, 340);
            btnGerarPdf.Name = "btnGerarPdf";
            btnGerarPdf.Size = new System.Drawing.Size(95, 34);
            btnGerarPdf.TabIndex = 18;
            btnGerarPdf.Text = "Gerar PDF";
            btnGerarPdf.UseVisualStyleBackColor = false;
            btnGerarPdf.Click += btnGerarPdf_Click;
            // 
            // FormGenero
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(guna2Panel2);
            Controls.Add(pnlDados);
            Name = "FormGenero";
            Text = "FormGenero";
            Load += FormGenero_Load;
            guna2Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGenero).EndInit();
            pnlDados.ResumeLayout(false);
            pnlDados.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtTempoLivro;
        private Guna.UI2.WinForms.Guna2ComboBox txtGenero;
        private Guna.UI2.WinForms.Guna2ComboBox txtAutorLivro;
        private Guna.UI2.WinForms.Guna2TextBox txtIsbn;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private Guna.UI2.WinForms.Guna2TextBox txtNomeGenero;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2DataGridView dgvGenero;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnExcluir;
        private Guna.UI2.WinForms.Guna2TextBox txtNomeGen;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2Panel pnlDados;
        private System.Windows.Forms.Button btnGerarPdf;
    }
}