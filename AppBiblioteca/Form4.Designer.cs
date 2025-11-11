
namespace AppBiblioteca
{
    partial class Form4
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            btnGerar = new System.Windows.Forms.Button();
            pnlDados = new Guna.UI2.WinForms.Guna2Panel();
            txtDataEmpre = new Guna.UI2.WinForms.Guna2TextBox();
            cbbLeitor = new Guna.UI2.WinForms.Guna2ComboBox();
            cbbLivro = new Guna.UI2.WinForms.Guna2ComboBox();
            label4 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            btnCadastrar = new System.Windows.Forms.Button();
            btnExcluir = new System.Windows.Forms.Button();
            btnLimpar = new System.Windows.Forms.Button();
            dgvEmpresttimo = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            btnDevolver = new System.Windows.Forms.Button();
            pnlDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresttimo).BeginInit();
            SuspendLayout();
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
            // pnlDados
            // 
            pnlDados.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            pnlDados.Controls.Add(btnDevolver);
            pnlDados.Controls.Add(txtDataEmpre);
            pnlDados.Controls.Add(cbbLeitor);
            pnlDados.Controls.Add(cbbLivro);
            pnlDados.Controls.Add(btnGerar);
            pnlDados.Controls.Add(label4);
            pnlDados.Controls.Add(label2);
            pnlDados.Controls.Add(label1);
            pnlDados.Controls.Add(btnCadastrar);
            pnlDados.Controls.Add(btnExcluir);
            pnlDados.Controls.Add(btnLimpar);
            pnlDados.CustomizableEdges = customizableEdges7;
            pnlDados.Dock = System.Windows.Forms.DockStyle.Left;
            pnlDados.Location = new System.Drawing.Point(0, 0);
            pnlDados.Name = "pnlDados";
            pnlDados.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pnlDados.Size = new System.Drawing.Size(214, 450);
            pnlDados.TabIndex = 10;
            // 
            // txtDataEmpre
            // 
            txtDataEmpre.BackColor = System.Drawing.Color.FromArgb(86, 57, 10);
            txtDataEmpre.BorderRadius = 4;
            txtDataEmpre.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            txtDataEmpre.CustomizableEdges = customizableEdges1;
            txtDataEmpre.DefaultText = "";
            txtDataEmpre.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            txtDataEmpre.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 226, 226);
            txtDataEmpre.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtDataEmpre.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(138, 138, 138);
            txtDataEmpre.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtDataEmpre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            txtDataEmpre.HoverState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            txtDataEmpre.Location = new System.Drawing.Point(7, 206);
            txtDataEmpre.Name = "txtDataEmpre";
            txtDataEmpre.PasswordChar = '\0';
            txtDataEmpre.PlaceholderText = "01-01-2001";
            txtDataEmpre.SelectedText = "";
            txtDataEmpre.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtDataEmpre.Size = new System.Drawing.Size(200, 36);
            txtDataEmpre.TabIndex = 15;
            txtDataEmpre.KeyPress += txtDataEmpre_KeyPress;
            // 
            // cbbLeitor
            // 
            cbbLeitor.BackColor = System.Drawing.Color.Transparent;
            cbbLeitor.BorderRadius = 4;
            cbbLeitor.BorderThickness = 0;
            cbbLeitor.CustomizableEdges = customizableEdges3;
            cbbLeitor.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            cbbLeitor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbbLeitor.FocusedColor = System.Drawing.Color.FromArgb(94, 148, 255);
            cbbLeitor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            cbbLeitor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            cbbLeitor.ForeColor = System.Drawing.Color.FromArgb(68, 88, 112);
            cbbLeitor.HoverState.BorderColor = System.Drawing.Color.Peru;
            cbbLeitor.ItemHeight = 30;
            cbbLeitor.Location = new System.Drawing.Point(7, 142);
            cbbLeitor.Name = "cbbLeitor";
            cbbLeitor.ShadowDecoration.CustomizableEdges = customizableEdges4;
            cbbLeitor.Size = new System.Drawing.Size(200, 36);
            cbbLeitor.TabIndex = 14;
            cbbLeitor.SelectedIndexChanged += cbbLeitor_SelectedIndexChanged;
            // 
            // cbbLivro
            // 
            cbbLivro.BackColor = System.Drawing.Color.Transparent;
            cbbLivro.BorderRadius = 4;
            cbbLivro.BorderThickness = 0;
            cbbLivro.CustomizableEdges = customizableEdges5;
            cbbLivro.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            cbbLivro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cbbLivro.FocusedColor = System.Drawing.Color.FromArgb(94, 148, 255);
            cbbLivro.FocusedState.BorderColor = System.Drawing.Color.FromArgb(94, 148, 255);
            cbbLivro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            cbbLivro.ForeColor = System.Drawing.Color.FromArgb(68, 88, 112);
            cbbLivro.HoverState.BorderColor = System.Drawing.Color.Peru;
            cbbLivro.ItemHeight = 30;
            cbbLivro.Location = new System.Drawing.Point(7, 80);
            cbbLivro.Name = "cbbLivro";
            cbbLivro.ShadowDecoration.CustomizableEdges = customizableEdges6;
            cbbLivro.Size = new System.Drawing.Size(200, 36);
            cbbLivro.TabIndex = 13;
            cbbLivro.SelectedIndexChanged += cbbLivro_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = System.Drawing.Color.Transparent;
            label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label4.ForeColor = System.Drawing.Color.AliceBlue;
            label4.Location = new System.Drawing.Point(8, 62);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(33, 15);
            label4.TabIndex = 10;
            label4.Text = "Livro";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = System.Drawing.Color.Transparent;
            label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label2.ForeColor = System.Drawing.Color.AliceBlue;
            label2.Location = new System.Drawing.Point(8, 188);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(94, 15);
            label2.TabIndex = 8;
            label2.Text = "Data da Retirada";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.Color.Transparent;
            label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            label1.ForeColor = System.Drawing.Color.AliceBlue;
            label1.Location = new System.Drawing.Point(7, 124);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(37, 15);
            label1.TabIndex = 7;
            label1.Text = "Leitor";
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
            // dgvEmpresttimo
            // 
            dgvEmpresttimo.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dgvEmpresttimo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(69, 42, 17);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(186, 157, 110);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvEmpresttimo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEmpresttimo.ColumnHeadersHeight = 22;
            dgvEmpresttimo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dgvEmpresttimo.DefaultCellStyle = dataGridViewCellStyle3;
            dgvEmpresttimo.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvEmpresttimo.GridColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dgvEmpresttimo.Location = new System.Drawing.Point(214, 0);
            dgvEmpresttimo.Name = "dgvEmpresttimo";
            dgvEmpresttimo.ReadOnly = true;
            dgvEmpresttimo.RowHeadersVisible = false;
            dgvEmpresttimo.RowTemplate.Height = 25;
            dgvEmpresttimo.Size = new System.Drawing.Size(586, 450);
            dgvEmpresttimo.TabIndex = 11;
            dgvEmpresttimo.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            dgvEmpresttimo.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvEmpresttimo.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            dgvEmpresttimo.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            dgvEmpresttimo.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            dgvEmpresttimo.ThemeStyle.BackColor = System.Drawing.Color.White;
            dgvEmpresttimo.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(245, 239, 231);
            dgvEmpresttimo.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(100, 88, 255);
            dgvEmpresttimo.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvEmpresttimo.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvEmpresttimo.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvEmpresttimo.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvEmpresttimo.ThemeStyle.HeaderStyle.Height = 22;
            dgvEmpresttimo.ThemeStyle.ReadOnly = true;
            dgvEmpresttimo.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            dgvEmpresttimo.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEmpresttimo.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            dgvEmpresttimo.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dgvEmpresttimo.ThemeStyle.RowsStyle.Height = 25;
            dgvEmpresttimo.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(231, 229, 255);
            dgvEmpresttimo.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(71, 69, 94);
            dgvEmpresttimo.CellContentClick += dgvEmprestimo_CellContentClick;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new System.Drawing.Point(7, 248);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new System.Drawing.Size(69, 23);
            btnDevolver.TabIndex = 16;
            btnDevolver.Text = "Devolvido";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(0, 60, 90);
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(dgvEmpresttimo);
            Controls.Add(pnlDados);
            Name = "Form4";
            Text = "Form4";
            pnlDados.ResumeLayout(false);
            pnlDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresttimo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnGerar;
        private Guna.UI2.WinForms.Guna2Panel pnlDados;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnLimpar;
        private Guna.UI2.WinForms.Guna2ComboBox cbbLeitor;
        private Guna.UI2.WinForms.Guna2ComboBox cbbLivro;
        private Guna.UI2.WinForms.Guna2TextBox txtDataEmpre;
        private Guna.UI2.WinForms.Guna2DataGridView dgvEmpresttimo;
        private System.Windows.Forms.Button btnDevolver;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
    }
}