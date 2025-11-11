using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AppBiblioteca
{
    public partial class FormCriar : Form
    {
        SqlConnection conectar;

        Usuario user = new Usuario();

        int COD_USUARIO;
        string NOME_USUARIO, SENHA_USUARIO;

        public FormCriar()
        {
            InitializeComponent();

            // Obtenha a string de conexão dinamicamente
            string connectionString = DatabaseConnection.GetConnectionString();

            txtSenha.MaxLength = 50;
            txtUser.MaxLength = 50;

            // Crie a conexão SQL com base na string de conexão dinâmica
            conectar = new SqlConnection(connectionString);         
        }

        public FormCriar(Usuario user)
        {
            string connectionString = DatabaseConnection.GetConnectionString();
            conectar = new SqlConnection(connectionString);

            InitializeComponent();
            COD_USUARIO = user.cod_usuario;
            txtUser.Text = user.nome_usuario;
            txtSenha.Text = user.senha_usuario;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            NOME_USUARIO = txtUser.Text;
            SENHA_USUARIO = txtSenha.Text;

            try
            {
                conectar.Open();
                SqlCommand cadastrar = new SqlCommand();

                if (SENHA_USUARIO == "" || NOME_USUARIO == "")
                {
                    MessageBox.Show("Nome de usuário ou senha não digitados. Tente novamente.", "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    conectar.Close();
                    txtUser.Focus();
                }
                else
                {
                    if (COD_USUARIO == 0)
                    {
                        cadastrar.CommandText = "INSERT INTO Usuario (nome_usuario, senha_usuario) VALUES('" + NOME_USUARIO + "', '" + SENHA_USUARIO + "')";
                    }
                    else
                    {
                        cadastrar.CommandText = "update Usuario set descricao= '" + txtUser.Text + "', '" + txtSenha.Text + "' Where COD_USUARIO= " + COD_USUARIO;

                        COD_USUARIO = 0;
                    }
                }
                cadastrar.Connection = conectar;

                cadastrar.ExecuteNonQuery();

                conectar.Close();

                MessageBox.Show("Usuário criado com Sucesso!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Conexão ao BD não efetuada!" + Convert.ToString(ex));
            }
            this.Close();
        }
        private void ckbMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.PasswordChar = ckbMostrar.Checked ? '\0' : '*';
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblVoltar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void FormCriar_Load(object sender, EventArgs e)
        {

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
