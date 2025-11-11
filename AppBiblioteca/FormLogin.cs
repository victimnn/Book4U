using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AppBiblioteca
{
    public partial class FormLogin : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("User32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("User32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        SqlConnection conectar;

        //dados de login padrao para o teste do prog
        private const string userPadrao = "admin";
        private const string senhaPadrao = "admin";

        public FormLogin()
        {
            InitializeComponent();

            // Obtenha a string de conexão dinamicamente
            string connectionString = DatabaseConnection.GetConnectionString();

            // Crie a conexão SQL com base na string de conexão dinâmica
            conectar = new SqlConnection(connectionString);
        }
        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string nomeUsuario = txtUser.Text;
            string senhaUsuario = txtSenha.Text;
            try
            {
                conectar.Open();
                SqlCommand verificar = new SqlCommand("SELECT * FROM Usuario WHERE nome_usuario = @nome_usuario AND senha_usuario = @senha_usuario", conectar);
                verificar.Parameters.AddWithValue("@nome_usuario", nomeUsuario);
                verificar.Parameters.AddWithValue("@senha_usuario", senhaUsuario);
                bool resultado = verificar.ExecuteReader().HasRows;



                if (resultado == true) //deu td certo com o login
                {
                    GerenciadordeCarregamento.form = 1;
                    ChamarCarregamento();
                }

                //----------------------------------------------------------------------------------------------------------------------------------------//
                else
                {
                    MessageBox.Show("Nome de usuário ou senha incorretos. Tente novamente.", "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    conectar.Close();
                    txtUser.Focus();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Não foi possível estabelecer conexão.", "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void AbrirForm<meuForm>() where meuForm : Form, new()
        {
            Form formulario = pnlPrincipal.Controls.OfType<meuForm>().FirstOrDefault();

            if (formulario == null)
            {
                formulario = new meuForm();
                formulario.TopLevel = false;
                formulario.FormBorderStyle = FormBorderStyle.None;
                formulario.Dock = DockStyle.Fill;
                pnlPrincipal.Controls.Add(formulario);
                pnlPrincipal.Tag = formulario;
                formulario.Show();
                formulario.BringToFront();
                formulario.FormClosed += new FormClosedEventHandler(FecharForms);
            }
            else
            {
                formulario.BringToFront();
            }
        }

        private void FecharForms(object sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms["FormCriar"] == null)
                lblCriar.BackColor = Color.Transparent;
        }

        public void ChamarCarregamento()
        {
            Form5 f5 = new Form5();
            this.Hide();
            f5.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimiza_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void lblCriar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AbrirForm<FormCriar>();
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtUser_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEsqueci_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void ckbLembrar_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            panel2.MouseDown += new MouseEventHandler(panel2_MouseDown);

            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void txtUser_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ') // Verifica se o caractere é um espaço
            {
                e.Handled = true; // Bloqueia o caractere de espaço
            }
        }

        private void txtSenha_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ') // Verifica se o caractere é um espaço
            {
                e.Handled = true; // Bloqueia o caractere de espaço
            }
        }
    }
}
