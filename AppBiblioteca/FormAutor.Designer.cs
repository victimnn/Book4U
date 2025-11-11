namespace AppBiblioteca
{
    partial class FormAutor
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlDados = new Guna.UI2.WinForms.Guna2Panel();
            btnCadastrar = new System.Windows.Forms.Button();
            btnGerarPdf = new System.Windows.Forms.Button();
            txtNacionalidade = new Guna.UI2.WinForms.Guna2TextBox();
            label5 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            txtNomeAutor = new Guna.UI2.WinForms.Guna2TextBox();
            btnExcluir = new System.Windows.Forms.Button();
            btnLimpar = new System.Windows.Forms.Button();
            dgvAutor = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            pnlDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAutor).BeginInit();
            guna2Panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlDados
            // 
            pnlDados.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            pnlDados.Controls.Add(btnCadastrar);
            pnlDados.Controls.Add(btnGerarPdf);
            pnlDados.Controls.Add(txtNacionalidade);
            pnlDados.Controls.Add(label5);
            pnlDados.Controls.Add(label1);
            pnlDados.Controls.Add(txtNomeAutor);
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
            // btnCadastrar
            // 
            btnCadastrar.BackColor = System.Drawing.Color.White;
            btnCadastrar.Location = new System.Drawing.Point(7, 279);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new System.Drawing.Size(200, 34);
            btnCadastrar.TabIndex = 6;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnGerarPdf
            // 
            btnGerarPdf.BackColor = System.Drawing.Color.White;
            btnGerarPdf.Location = new System.Drawing.Point(60, 342);
            btnGerarPdf.Name = "btnGerarPdf";
            btnGerarPdf.Size = new System.Drawing.Size(95, 34);
            btnGerarPdf.TabIndex = 17;
            btnGerarPdf.Text = "Gerar PDF";
            btnGerarPdf.UseVisualStyleBackColor = false;
            btnGerarPdf.Click += btnGerarPdf_Click;
            // 
            // txtNacionalidade
            // 
            txtNacionalidade.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            txtNacionalidade.BorderRadius = 4;
            txtNacionalidade.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            txtNacionalidade.Cursor = System.Windows.Forms.Cursors.IBeam;
            txtNacionalidade.CustomizableEdges = customizableEdges1;
            txtNacionalidade.DefaultText = "";
            txtNacionalidade.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtNacionalidade.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtNacionalidade.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtNacionalidade.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtNacionalidade.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtNacionalidade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtNacionalidade.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtNacionalidade.Location = new System.Drawing.Point(7, 164);
            txtNacionalidade.Name = "txtNacionalidade";
            txtNacionalidade.PasswordChar = '\0';
            txtNacionalidade.PlaceholderText = "Nacionalidade do Autor";
            txtNacionalidade.SelectedText = "";
            txtNacionalidade.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtNacionalidade.Size = new System.Drawing.Size(200, 36);
            txtNacionalidade.TabIndex = 16;
            txtNacionalidade.KeyPress += txtNacionalidade_KeyPress;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = System.Drawing.Color.Transparent;
            label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label5.ForeColor = System.Drawing.Color.AliceBlue;
            label5.Location = new System.Drawing.Point(8, 146);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(83, 15);
            label5.TabIndex = 15;
            label5.Text = "Nacionalidade";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.Color.Transparent;
            label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label1.ForeColor = System.Drawing.Color.AliceBlue;
            label1.Location = new System.Drawing.Point(8, 76);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(40, 15);
            label1.TabIndex = 11;
            label1.Text = "Nome";
            // 
            // txtNomeAutor
            // 
            txtNomeAutor.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            txtNomeAutor.BorderRadius = 4;
            txtNomeAutor.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dot;
            txtNomeAutor.Cursor = System.Windows.Forms.Cursors.IBeam;
            txtNomeAutor.CustomizableEdges = customizableEdges3;
            txtNomeAutor.DefaultText = "";
            txtNomeAutor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtNomeAutor.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtNomeAutor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtNomeAutor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtNomeAutor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtNomeAutor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtNomeAutor.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtNomeAutor.Location = new System.Drawing.Point(7, 94);
            txtNomeAutor.Name = "txtNomeAutor";
            txtNomeAutor.PasswordChar = '\0';
            txtNomeAutor.PlaceholderText = "Nome do Autor";
            txtNomeAutor.SelectedText = "";
            txtNomeAutor.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtNomeAutor.Size = new System.Drawing.Size(200, 36);
            txtNomeAutor.TabIndex = 1;
            txtNomeAutor.KeyPress += txtNomeAutor_KeyPress;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = System.Drawing.Color.White;
            btnExcluir.Location = new System.Drawing.Point(108, 239);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new System.Drawing.Size(99, 34);
            btnExcluir.TabIndex = 5;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = System.Drawing.Color.White;
            btnLimpar.Location = new System.Drawing.Point(7, 239);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new System.Drawing.Size(95, 34);
            btnLimpar.TabIndex = 4;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // dgvAutor
            // 
            dgvAutor.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dgvAutor.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(69, 42, 17);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(186, 157, 110);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvAutor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAutor.ColumnHeadersHeight = 22;
            dgvAutor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvAutor.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAutor.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvAutor.GridColor = System.Drawing.Color.FromArgb(231, 229, 255);
            dgvAutor.Location = new System.Drawing.Point(0, 0);
            dgvAutor.Name = "dgvAutor";
            dgvAutor.ReadOnly = true;
            dgvAutor.RowHeadersVisible = false;
            dgvAutor.RowTemplate.Height = 25;
            dgvAutor.Size = new System.Drawing.Size(586, 450);
            dgvAutor.TabIndex = 8;
            dgvAutor.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            dgvAutor.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvAutor.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            dgvAutor.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            dgvAutor.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            dgvAutor.ThemeStyle.BackColor = System.Drawing.Color.White;
            dgvAutor.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(231, 229, 255);
            dgvAutor.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(100, 88, 255);
            dgvAutor.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvAutor.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvAutor.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvAutor.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvAutor.ThemeStyle.HeaderStyle.Height = 22;
            dgvAutor.ThemeStyle.ReadOnly = true;
            dgvAutor.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            dgvAutor.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAutor.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvAutor.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dgvAutor.ThemeStyle.RowsStyle.Height = 25;
            dgvAutor.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(231, 229, 255);
            dgvAutor.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dgvAutor.CellContentClick += dgvAutor_CellContentClick;
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = System.Drawing.Color.FromArgb(86, 57, 100);
            guna2Panel1.Controls.Add(dgvAutor);
            guna2Panel1.CustomizableEdges = customizableEdges7;
            guna2Panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            guna2Panel1.Location = new System.Drawing.Point(214, 0);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2Panel1.Size = new System.Drawing.Size(586, 450);
            guna2Panel1.TabIndex = 10;
            // 
            // FormAutor
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(guna2Panel1);
            Controls.Add(pnlDados);
            Name = "FormAutor";
            Text = "FormAutor";
            Load += FormAutor_Load;
            pnlDados.ResumeLayout(false);
            pnlDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAutor).EndInit();
            guna2Panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlDados;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCadastrar;
        private Guna.UI2.WinForms.Guna2TextBox txtNomeAutor;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnLimpar;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAutor;
        private Guna.UI2.WinForms.Guna2TextBox txtNacionalidade;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Button btnGerarPdf;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}