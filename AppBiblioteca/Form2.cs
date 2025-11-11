using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace AppBiblioteca
{
    public partial class Form2 : Form
    {

        SqlConnection conectar;
        SqlDataAdapter dados;
        SqlCommandBuilder cmd;
        DataTable datb;
        Functions func = new Functions();

        Livro livro = new Livro();

        int ID_LIVRO;
        string NOME_LIVRO, TEMPO_LIVRO;
        long ISBN_LIVRO;

        string fk_genero, fk_autor;

        // Dicionários para armazenar os IDs dos autores e gêneros
        Dictionary<string, int> autores = new Dictionary<string, int>();
        Dictionary<string, int> generos = new Dictionary<string, int>();

        public Form2()
        {
            InitializeComponent();

            txtIsbn.MaxLength = 15;
            txtNomeLivro.MaxLength = 100;


            // Obtenha a string de conexão dinamicamente
            string connectionString = DatabaseConnection.GetConnectionString();

            // Crie a conexão SQL com base na string de conexão dinâmica
            conectar = new SqlConnection(connectionString);
            Atualiza();
        }

        public Form2(Livro livro)
        {
            InitializeComponent();
            string connectionString = DatabaseConnection.GetConnectionString();
            conectar = new SqlConnection(connectionString);

            this.Text = "Cadastro Livro";
            ID_LIVRO = livro.id_livro;
            txtNomeLivro.Text = livro.nome_livro;
            txtAutorLivro.Text = livro.fk_id_autor_livro.ToString();
            txtGenero.Text = livro.fk_id_genero_livro.ToString();
            txtIsbn.Text = livro.isbn_livro.ToString();
            txtTempoLivro.Text = livro.tempo_livro;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            func.limparTxts(txtIsbn, txtNomeLivro, txtTempoLivro);
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            func.excluitLivro(dgvLivros, conectar);
            Atualiza();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            func.cadastrarLivro(NOME_LIVRO, ISBN_LIVRO, TEMPO_LIVRO, fk_genero, fk_autor, ID_LIVRO, conectar, txtIsbn, txtNomeLivro, txtAutorLivro, txtGenero, txtTempoLivro);
            Atualiza();
        }

        private void dgvLivros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtIsbn.Text = dgvLivros.SelectedRows[0].Cells[1].Value.ToString();
            txtNomeLivro.Text = dgvLivros.SelectedRows[0].Cells[2].Value.ToString();
            txtTempoLivro.Text = dgvLivros.SelectedRows[0].Cells[3].Value.ToString();
        }

        public void Atualiza()
        {
            try
            {
                if (conectar.State == ConnectionState.Open)
                {
                    conectar.Close();
                }
                conectar.Open();
                dados = new SqlDataAdapter("SELECT id_livro as ID_LIVRO, isbn_livro as ISBN, nome_livro as Nome, tempo_livro as Tombo, nome_autor as Autor, nome_genero as 'Gênero' FROM Livro INNER JOIN Autor on id_autor = fk_id_autor_livro INNER JOIN Genero ON id_genero = fk_id_genero_livro", conectar);
                datb = new DataTable();
                dados.Fill(datb);
                conectar.Close();

                dgvLivros.DataSource = datb;
                dgvLivros.Refresh();

                CarregarDadosComboBoxNomeAutor();
                CarregarDadosComboBoxGenero();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao atualizar os dados: " + ex.Message);
            }
        }

        public void CarregarDadosComboBoxNomeAutor()
        {
            string query = "SELECT nome_autor, id_autor FROM Autor";

            using (SqlConnection connection = new SqlConnection(DatabaseConnection.GetConnectionString()))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    txtAutorLivro.Items.Clear();
                    autores.Clear();

                    while (reader.Read())
                    {
                        string nomeAutor = reader["nome_autor"].ToString();
                        int idAutor = (int)reader["id_autor"];
                        txtAutorLivro.Items.Add(nomeAutor);
                        autores.Add(nomeAutor, idAutor);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        public void CarregarDadosComboBoxGenero()
        {
            string query = "SELECT nome_genero, id_genero FROM Genero";

            using (SqlConnection connection = new SqlConnection(DatabaseConnection.GetConnectionString()))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    txtGenero.Items.Clear();
                    generos.Clear();

                    while (reader.Read())
                    {
                        string nomeGenero = reader["nome_genero"].ToString();
                        int idGenero = (int)reader["id_genero"];
                        txtGenero.Items.Add(nomeGenero);
                        generos.Add(nomeGenero, idGenero);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void txtAutorLivro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtAutorLivro.SelectedItem != null)
            {
                string nomeSelecionado = txtAutorLivro.SelectedItem.ToString();
                if (autores.ContainsKey(nomeSelecionado))
                {
                    fk_autor = autores[nomeSelecionado].ToString(); // Garantir que o valor correto é atribuído
                }
            }
        }

        private void txtGenero_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtGenero.SelectedItem != null)
            {
                string nomeSelecionado = txtGenero.SelectedItem.ToString();
                if (generos.ContainsKey(nomeSelecionado))
                {
                    fk_genero = generos[nomeSelecionado].ToString(); // Garantir que o valor correto é atribuído
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void txtTempoLivro_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtIsbn_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNomeLivro_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAutorLivro_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void txtIsbn_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloqueia a tecla
            }
        }

        private void txtTempoLivro_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '/' && e.KeyChar != '-' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloqueia a tecla
            }
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            func.salvarPdf(gerarPdf);
        }
        public void gerarPdf(string caminho)
        {
            Document doc = new Document(PageSize.A4);
            string pasta = Path.GetDirectoryName(caminho);
            if (!Directory.Exists(pasta))
            {
                Directory.CreateDirectory(pasta);
            }

            PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(caminho, FileMode.Create));
            doc.Open();

            // Criar uma tabela com 2 colunas para o cabeçalho
            PdfPTable headerTable = new PdfPTable(2);
            headerTable.WidthPercentage = 100; // Largura total da tabela
            headerTable.SetWidths(new float[] { 1f, 0.5f }); // Ajustar as proporções das colunas

            // Adicionar o título
            PdfPCell titleCell = new PdfPCell(new Phrase("Relatório de Livros", FontFactory.GetFont("Arial", 24)));
            titleCell.Border = iTextSharp.text.Rectangle.NO_BORDER; // Sem borda
            titleCell.HorizontalAlignment = Element.ALIGN_LEFT; // Alinhamento à esquerda
            titleCell.VerticalAlignment = Element.ALIGN_MIDDLE; // Alinhamento vertical ao meio
            headerTable.AddCell(titleCell);

            // Adicionar a imagem
            string caminhoImagem = @"C:\Users\victo\OneDrive\Área de Trabalho\Minha Pasta\Biblioteca\v6-novasfuncs\AppBiblioteca\Resources\PadEscuro.png"; 
            // Ajuste o caminho da sua imagem
            if (File.Exists(caminhoImagem))
            {
                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(caminhoImagem);
                img.ScaleToFit(80f, 80f); // Ajustar o tamanho da imagem
                PdfPCell imageCell = new PdfPCell(img);
                imageCell.Border = iTextSharp.text.Rectangle.NO_BORDER; // Sem borda
                imageCell.HorizontalAlignment = Element.ALIGN_RIGHT; // Alinhamento à direita
                imageCell.VerticalAlignment = Element.ALIGN_MIDDLE; // Alinhamento vertical ao meio
                headerTable.AddCell(imageCell);
            }
            else
            {
                // Caso a imagem não seja encontrada, adicionar um aviso
                PdfPCell emptyCell = new PdfPCell(new Phrase("Imagem não encontrada", FontFactory.GetFont("Arial", 10)));
                emptyCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                emptyCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                emptyCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                headerTable.AddCell(emptyCell);
            }

            // Adicionar a tabela do cabeçalho ao documento
            doc.Add(headerTable);
            doc.Add(new Paragraph(" ")); // Espaço

            // Criar a tabela de dados
            PdfPTable table = new PdfPTable(dgvLivros.Columns.Count);
            foreach (DataGridViewColumn column in dgvLivros.Columns)
            {
                PdfPCell headerCell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                headerCell.BackgroundColor = new BaseColor(186, 157, 110); ;
                table.AddCell(headerCell);
            }

            foreach (DataGridViewRow row in dgvLivros.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Visible)
                    {
                        table.AddCell(new Phrase(cell.Value?.ToString() ?? string.Empty, FontFactory.GetFont("Arial", 12)));
                    }
                }
            }

            // Adicionar a tabela de dados ao documento
            doc.Add(table);
            doc.Close();

            System.Diagnostics.Process.Start(new ProcessStartInfo
            {
                FileName = caminho,
                UseShellExecute = true // Permite que o sistema escolha o aplicativo padrão para abrir o arquivo
            });
        }
    }
}
