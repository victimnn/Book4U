
namespace AppBiblioteca
{
    partial class Form5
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            timer1 = new System.Windows.Forms.Timer(components);
            cpbCarregando = new Guna.UI2.WinForms.Guna2CircleProgressBar();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick_1;
            // 
            // cpbCarregando
            // 
            cpbCarregando.FillColor = System.Drawing.Color.FromArgb(217, 166, 121);
            cpbCarregando.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            cpbCarregando.ForeColor = System.Drawing.Color.White;
            cpbCarregando.Location = new System.Drawing.Point(324, 105);
            cpbCarregando.Minimum = 0;
            cpbCarregando.Name = "cpbCarregando";
            cpbCarregando.ProgressColor = System.Drawing.Color.FromArgb(89, 55, 47);
            cpbCarregando.ProgressColor2 = System.Drawing.Color.FromArgb(64, 36, 30);
            cpbCarregando.ShadowDecoration.BorderRadius = 8;
            customizableEdges1.BottomLeft = false;
            customizableEdges1.BottomRight = false;
            customizableEdges1.TopLeft = false;
            customizableEdges1.TopRight = false;
            cpbCarregando.ShadowDecoration.CustomizableEdges = customizableEdges1;
            cpbCarregando.ShadowDecoration.Depth = 15;
            cpbCarregando.ShadowDecoration.Enabled = true;
            cpbCarregando.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            cpbCarregando.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(1);
            cpbCarregando.ShowText = true;
            cpbCarregando.Size = new System.Drawing.Size(350, 350);
            cpbCarregando.TabIndex = 0;
            cpbCarregando.Text = "Carregando...";
            cpbCarregando.TextMode = Guna.UI2.WinForms.Enums.ProgressBarTextMode.Custom;
            // 
            // Form5
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(166, 117, 75);
            ClientSize = new System.Drawing.Size(995, 556);
            ControlBox = false;
            Controls.Add(cpbCarregando);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "Form5";
            Text = "Form5";
            Load += Form5_Load;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2CircleProgressBar cpbCarregando;
    }
}