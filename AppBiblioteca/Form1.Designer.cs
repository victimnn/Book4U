
using System;
using System.Windows.Forms;

namespace AppBiblioteca
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel1 = new Panel();
            lclCadastro = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblTamanho = new Label();
            btnMinimiza = new Button();
            btnExit = new Button();
            pnlLado = new Panel();
            btnGenero = new Button();
            btnAutor = new Button();
            button3 = new Button();
            button1 = new Button();
            button2 = new Button();
            guna2GradientButton1 = new Guna.UI2.WinForms.Guna2GradientButton();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            pnlPrincipal = new Guna.UI2.WinForms.Guna2GradientPanel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            pnlLado.SuspendLayout();
            pnlPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = System.Drawing.Color.FromArgb(166, 117, 75);
            panel1.Controls.Add(lclCadastro);
            panel1.Controls.Add(lblTamanho);
            panel1.Controls.Add(btnMinimiza);
            panel1.Controls.Add(btnExit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1204, 45);
            panel1.TabIndex = 0;
            panel1.MouseDown += panel1_MouseDown;
            panel1.MouseEnter += pnlPrincipal_MouseEnter;
            // 
            // lclCadastro
            // 
            lclCadastro.BackColor = System.Drawing.Color.Transparent;
            lclCadastro.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lclCadastro.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            lclCadastro.Location = new System.Drawing.Point(214, 7);
            lclCadastro.Name = "lclCadastro";
            lclCadastro.Size = new System.Drawing.Size(48, 27);
            lclCadastro.TabIndex = 5;
            lclCadastro.Text = "lalala";
            lclCadastro.Visible = false;
            lclCadastro.Click += lclCadastro_Click;
            // 
            // lblTamanho
            // 
            lblTamanho.AutoSize = true;
            lblTamanho.Font = new System.Drawing.Font("Segoe UI Semibold", 6.75F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
            lblTamanho.Location = new System.Drawing.Point(12, 15);
            lblTamanho.Name = "lblTamanho";
            lblTamanho.Size = new System.Drawing.Size(180, 12);
            lblTamanho.TabIndex = 4;
            lblTamanho.Text = "Passe o Mouse aqui para minimizar o menu";
            // 
            // btnMinimiza
            // 
            btnMinimiza.BackgroundImage = Properties.Resources.minimieze;
            btnMinimiza.BackgroundImageLayout = ImageLayout.Center;
            btnMinimiza.Cursor = Cursors.Hand;
            btnMinimiza.FlatAppearance.BorderSize = 0;
            btnMinimiza.FlatStyle = FlatStyle.Flat;
            btnMinimiza.Location = new System.Drawing.Point(1092, 0);
            btnMinimiza.Name = "btnMinimiza";
            btnMinimiza.Size = new System.Drawing.Size(53, 45);
            btnMinimiza.TabIndex = 3;
            btnMinimiza.UseVisualStyleBackColor = true;
            btnMinimiza.Click += btnMinimiza_Click;
            // 
            // btnExit
            // 
            btnExit.BackgroundImage = Properties.Resources._5208412_cancel_close_cross_delete_exit_icon__1_;
            btnExit.BackgroundImageLayout = ImageLayout.Center;
            btnExit.Cursor = Cursors.Hand;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new System.Drawing.Point(1151, 0);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(53, 45);
            btnExit.TabIndex = 2;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // pnlLado
            // 
            pnlLado.BackColor = System.Drawing.Color.FromArgb(166, 117, 75);
            pnlLado.Controls.Add(btnGenero);
            pnlLado.Controls.Add(btnAutor);
            pnlLado.Controls.Add(button3);
            pnlLado.Controls.Add(button1);
            pnlLado.Controls.Add(button2);
            pnlLado.Dock = DockStyle.Left;
            pnlLado.Location = new System.Drawing.Point(0, 45);
            pnlLado.Name = "pnlLado";
            pnlLado.Size = new System.Drawing.Size(214, 540);
            pnlLado.TabIndex = 2;
            pnlLado.MouseEnter += pnlLado_MouseEnter;
            // 
            // btnGenero
            // 
            btnGenero.BackColor = System.Drawing.Color.FromArgb(89, 55, 47);
            btnGenero.FlatStyle = FlatStyle.Popup;
            btnGenero.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnGenero.ForeColor = System.Drawing.Color.Snow;
            btnGenero.Location = new System.Drawing.Point(5, 137);
            btnGenero.Name = "btnGenero";
            btnGenero.Size = new System.Drawing.Size(99, 34);
            btnGenero.TabIndex = 8;
            btnGenero.Text = "Gêneros";
            btnGenero.UseVisualStyleBackColor = false;
            btnGenero.Visible = false;
            btnGenero.Click += btnGenero_Click;
            // 
            // btnAutor
            // 
            btnAutor.BackColor = System.Drawing.Color.FromArgb(89, 55, 47);
            btnAutor.FlatStyle = FlatStyle.Popup;
            btnAutor.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnAutor.ForeColor = System.Drawing.Color.Snow;
            btnAutor.Location = new System.Drawing.Point(108, 137);
            btnAutor.Name = "btnAutor";
            btnAutor.Size = new System.Drawing.Size(99, 34);
            btnAutor.TabIndex = 7;
            btnAutor.Text = "Autores";
            btnAutor.UseVisualStyleBackColor = false;
            btnAutor.Visible = false;
            btnAutor.Click += btnAutor_Click;
            // 
            // button3
            // 
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            button3.Image = Properties.Resources.emprestimo;
            button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button3.Location = new System.Drawing.Point(0, 307);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(217, 61);
            button3.TabIndex = 2;
            button3.Text = "  Empréstimos";
            button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            button3.TextImageRelation = TextImageRelation.ImageBeforeText;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            button3.MouseEnter += button3_MouseEnter;
            button3.MouseLeave += button3_MouseLeave;
            // 
            // button1
            // 
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            button1.Image = Properties.Resources.book;
            button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button1.Location = new System.Drawing.Point(0, 173);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(217, 61);
            button1.TabIndex = 1;
            button1.Tag = "";
            button1.Text = "Livros";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            button1.MouseEnter += button1_MouseEnter;
            button1.MouseLeave += button1_MouseLeave;
            // 
            // button2
            // 
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(190, 135, 95);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            button2.Image = Properties.Resources.leito;
            button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button2.Location = new System.Drawing.Point(0, 240);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(217, 61);
            button2.TabIndex = 0;
            button2.Text = "Leitores";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            button2.MouseEnter += button2_MouseEnter;
            button2.MouseLeave += button2_MouseLeave;
            // 
            // pnlPrincipal
            // 
            pnlPrincipal.BackColor = System.Drawing.Color.FromArgb(10, 100, 140);
            pnlPrincipal.Controls.Add(pictureBox1);
            pnlPrincipal.CustomizableEdges = customizableEdges3;
            pnlPrincipal.Dock = DockStyle.Fill;
            pnlPrincipal.FillColor = System.Drawing.Color.FromArgb(194, 166, 120);
            pnlPrincipal.FillColor2 = System.Drawing.Color.FromArgb(210, 185, 147);
            pnlPrincipal.Location = new System.Drawing.Point(214, 45);
            pnlPrincipal.Name = "pnlPrincipal";
            pnlPrincipal.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlPrincipal.Size = new System.Drawing.Size(990, 540);
            pnlPrincipal.TabIndex = 3;
            pnlPrincipal.MouseEnter += pnlPrincipal_MouseEnter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = System.Drawing.Color.Transparent;
            pictureBox1.Image = Properties.Resources.image_removebg_preview1;
            pictureBox1.Location = new System.Drawing.Point(130, 95);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(730, 350);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(1204, 585);
            Controls.Add(pnlPrincipal);
            Controls.Add(pnlLado);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Librau";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlLado.ResumeLayout(false);
            pnlPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlLado;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnMinimiza;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private Guna.UI2.WinForms.Guna2GradientButton guna2GradientButton1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2GradientPanel pnlPrincipal;
        private Label lblTamanho;
        private Guna.UI2.WinForms.Guna2HtmlLabel lclCadastro;
        private Button btnGenero;
        private Button btnAutor;
        private PictureBox pictureBox1;
    }
}

