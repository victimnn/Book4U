using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Diagnostics;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace AppBiblioteca
{
    public partial class FormAutor : Form
    {
        SqlConnection conectar;
        SqlDataAdapter dados; //mostra os codigos
        SqlCommandBuilder cmd; // mostra no grid
        DataTable datb;
        Functions func = new Functions();

        Autor autor = new Autor();

        int ID_AUTOR;
        string NOME_AUTOR, NACIONALIDADE_AUTOR;

        public FormAutor()
        {
            InitializeComponent();

            // Obtenha a string de conexão dinamicamente
            string connectionString = DatabaseConnection.GetConnectionString();

            txtNomeAutor.MaxLength = 50;
            txtNacionalidade.MaxLength = 50;

            // Crie a conexão SQL com base na string de conexão dinâmica
            conectar = new SqlConnection(connectionString);

            
            Atualiza();
        }
        public FormAutor(Autor autor)
        {
            string connectionString = DatabaseConnection.GetConnectionString();
            conectar = new SqlConnection(connectionString);

            InitializeComponent();
            this.Text = "Cadastro Autor";
            ID_AUTOR = autor.id_autor;
            txtNomeAutor.Text = autor.nome_autor;
            txtNacionalidade.Text = autor.nacionalidade_autor;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            // Chame a função excluirAutor, passando o DataGridView e a conexão
            func.excluirAutor(dgvAutor, conectar);
            Atualiza();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            // Chamar a função cadastrarAutor, passando os campos de texto e a conexão
            func.cadastrarAutor(txtNomeAutor, txtNacionalidade, conectar, NOME_AUTOR, NACIONALIDADE_AUTOR, ID_AUTOR);
            Atualiza();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            func.limparTxts(txtNacionalidade, txtNomeAutor);
        }

        private void btnGerarPdf_Click(object sender, EventArgs e)
        {
            func.salvarPdf(gerarPdf);
        }

        private void dgvAutor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNomeAutor.Text = dgvAutor.SelectedRows[0].Cells[1].Value.ToString();
            txtNacionalidade.Text = dgvAutor.SelectedRows[0].Cells[2].Value.ToString();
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
                string query = "SELECT A.id_autor AS ID_AUTOR, A.nome_autor AS Nome, A.nacionalidade_autor AS Nacionalidade, " +
                       "COUNT(L.id_livro) AS 'Livros Cadastrados' " +
                       "FROM Autor A " +
                       "LEFT JOIN Livro L ON A.id_autor = L.fk_id_autor_livro " +
                       "GROUP BY A.id_autor, A.nome_autor, A.nacionalidade_autor";

                // Prepara o DataAdapter e preenche o DataTable
                SqlDataAdapter dados = new SqlDataAdapter(query, conectar);
                datb = new DataTable();
                dados.Fill(datb);

                dgvAutor.DataSource = datb;
                conectar.Close();

                // Atualiza o DataGridView
                dgvAutor.Refresh();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
            }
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
            PdfPCell titleCell = new PdfPCell(new Phrase("Relatório de Autores", FontFactory.GetFont("Arial", 24)));
            titleCell.Border = Rectangle.NO_BORDER; // Sem borda
            titleCell.HorizontalAlignment = Element.ALIGN_LEFT; // Alinhamento à esquerda
            titleCell.VerticalAlignment = Element.ALIGN_MIDDLE; // Alinhamento vertical ao meio
            headerTable.AddCell(titleCell);

            // Adicionar a imagem
            string caminhoImagem = @"C:\Users\victo\OneDrive\Área de Trabalho\Minha Pasta\Biblioteca\v6-novasfuncs\AppBiblioteca\Resources\PadEscuro.png";
            // Ajuste o caminho da sua imagem
            if (File.Exists(caminhoImagem))
            {
                Image img = Image.GetInstance(caminhoImagem);
                img.ScaleToFit(80f, 80f); // Ajustar o tamanho da imagem
                PdfPCell imageCell = new PdfPCell(img);
                imageCell.Border = Rectangle.NO_BORDER; // Sem borda
                imageCell.HorizontalAlignment = Element.ALIGN_RIGHT; // Alinhamento à direita
                imageCell.VerticalAlignment = Element.ALIGN_MIDDLE; // Alinhamento vertical ao meio
                headerTable.AddCell(imageCell);
            }
            else
            {
                // Caso a imagem não seja encontrada, adicionar um aviso
                PdfPCell emptyCell = new PdfPCell(new Phrase("Imagem não encontrada", FontFactory.GetFont("Arial", 10)));
                emptyCell.Border = Rectangle.NO_BORDER;
                emptyCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                emptyCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                headerTable.AddCell(emptyCell);
            }

            // Adicionar a tabela do cabeçalho ao documento
            doc.Add(headerTable);
            doc.Add(new Paragraph(" ")); // Espaço

            // Criar a tabela de dados
            PdfPTable table = new PdfPTable(dgvAutor.Columns.Count);
            foreach (DataGridViewColumn column in dgvAutor.Columns)
            {
                PdfPCell headerCell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                headerCell.BackgroundColor = new BaseColor(186, 157, 110); ;
                table.AddCell(headerCell);
            }

            foreach (DataGridViewRow row in dgvAutor.Rows)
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

        private void FormAutor_Load(object sender, EventArgs e)
        {
            Atualiza();
        }
        private void txtNomeAutor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '.' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloqueia a tecla
            }
        }
        private void txtNacionalidade_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloqueia a tecla
            }
        }

        private void pnlDados_MouseEnter(object sender, EventArgs e)
        {
            
        }
    }
}
