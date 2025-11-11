using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace AppBiblioteca
{
    public partial class Login : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("User32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("User32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private SqlConnection conectar;

        private int firstWidth = 58;
        private int firstHeight = 420;
        private int newWidth = 210;
        private int newHeight = 420;

        private string livrosCad = "Livros Cadastrados: ";
        private int totalLivros = 0;

        private string usersCad = "Leitores Cadastrados: ";
        private int totalUsers = 0;

        private Form formAtivo = null;

        public Login()
        {
            InitializeComponent();
            string connectionString = DatabaseConnection.GetConnectionString();
            conectar = new SqlConnection(connectionString);
        }
       


        // Método para abrir formulários de forma genérica
        private void AbrirOuFecharForm<T>(Button btn) where T : Form, new()
        {
            // Verifica se o formulário já está ativo
            if (formAtivo != null && formAtivo.GetType() == typeof(T))
            {
                // Se o formulário já está ativo, fecha-o e volta à tela inicial
                formAtivo.Close();
                formAtivo = null;
                AbrirFormInicial(); // Volta para a tela inicial
                pictureBox1.Visible = true;
                pnlPrincipal.Refresh();
            }
            else
            {
                // Caso contrário, abre o novo formulário e fecha o anterior
                if (formAtivo != null)
                {
                    formAtivo.Close(); // Fecha o formulário anterior
                }

                formAtivo = new T();
                formAtivo.TopLevel = false;
                formAtivo.FormBorderStyle = FormBorderStyle.None;
                formAtivo.Dock = DockStyle.Fill;
                pnlPrincipal.Controls.Add(formAtivo);
                pnlPrincipal.Tag = formAtivo;
                formAtivo.Show();
                formAtivo.BringToFront();
            }
        }

        // Método para abrir a tela inicial
        private void AbrirFormInicial()
        {
            // Aqui você pode definir como a tela inicial será exibida
            pnlPrincipal.Controls.Clear(); // Limpa o painel principal para mostrar a tela inicial
        }

        // Método genérico para atualizar cores dos botões
        private void AtualizarCorBotoes(Button btnSelecionado, params Button[] outrosBotoes)
        {
            btnSelecionado.BackColor = Color.FromArgb(100, 75, 45);
            btnSelecionado.ForeColor = Color.White;

            foreach (var btn in outrosBotoes)
            {
                btn.BackColor = Color.FromArgb(166, 117, 75);
                btn.ForeColor = Color.Black;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimiza_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirOuFecharForm<Form2>(button1);
            AtualizarCorBotoes(button1, button2, button3);
            lclCadastro.Visible = true;
            lclCadastro.Text = livrosCad + totalLivros;
            AtualizarContadores();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirOuFecharForm<Form3>(button2);
            AtualizarCorBotoes(button2, button1, button3);
            lclCadastro.Visible = true;
            lclCadastro.Text = usersCad + totalUsers;
            AtualizarContadores();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirOuFecharForm<Form4>(button3);
            AtualizarCorBotoes(button3, button1, button2);
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            MudarTamanho();
            button1.ForeColor = Color.White;
            MostrarBot();
            AtualizarContadores();
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            MudarTamanho();
            button2.ForeColor = Color.White;
            AtualizarContadores();
            DesligarBot();
        }

        private void button3_MouseEnter(object sender, EventArgs e)
        {
            MudarTamanho();
            button3.ForeColor = Color.White;
            DesligarBot();
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.ForeColor = Color.Black;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.ForeColor = Color.Black;
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            button3.ForeColor = Color.Black;
        }

        private void pnlLado_MouseEnter(object sender, EventArgs e)
        {
            MudarTamanho();
        }

        private void pnlPrincipal_MouseEnter(object sender, EventArgs e)
        {
            DiminuirTamanho();
            DesligarBot();
        }

        private void MudarTamanho()
        {
            pnlLado.Size = new Size(newWidth, newHeight);
        }

        private void DiminuirTamanho()
        {
            pnlLado.Size = new Size(firstWidth, firstHeight);
        }

        private void DesligarBot()
        {
            btnAutor.Visible = false;
            btnGenero.Visible = false;
        }

        private void MostrarBot()
        {
            btnAutor.Visible = true;
            btnGenero.Visible = true;
        }

        public void AtualizarContadores()
        {
            using (SqlConnection connection = new SqlConnection(DatabaseConnection.GetConnectionString()))
            {
                try
                {
                    conectar.Open();

                    totalUsers = ExecutarScalar("SELECT COUNT(*) FROM Leitor");
                    totalLivros = ExecutarScalar("SELECT COUNT(*) FROM Livro");

                    conectar.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro: {ex.Message}");
                }
            }
        }

        private int ExecutarScalar(string query)
        {
            using (SqlCommand command = new SqlCommand(query, conectar))
            {
                return (int)command.ExecuteScalar();
            }
        }

        private void btnGenero_Click(object sender, EventArgs e)
        {
            AbrirOuFecharForm<FormGenero>(btnGenero);
            lclCadastro.Visible = false;
            AtualizarCorBotoes(btnGenero, button1, button2);
        }

        private void btnAutor_Click(object sender, EventArgs e)
        {
            AbrirOuFecharForm<FormAutor>(btnAutor);
            lclCadastro.Visible = false;
            AtualizarCorBotoes(btnAutor, button1, button2);
        }

        private void lclCadastro_Click(object sender, EventArgs e)
        {
            // Evento sem código, preservado
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}
