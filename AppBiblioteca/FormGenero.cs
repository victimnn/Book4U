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
    public partial class FormGenero : Form
    {

        SqlConnection conectar;
        SqlDataAdapter dados; //mostra os codigos
        SqlCommandBuilder cmd; // mostra no grid
        DataTable datb;
        Functions func = new Functions();

        Genero genero = new Genero();

        int ID_GENERO;
        string NOME_GENERO;

        public FormGenero()
        {
            InitializeComponent();

            // Obtenha a string de conexão dinamicamente
            string connectionString = DatabaseConnection.GetConnectionString();

            txtNomeGen.MaxLength = 30;

            // Crie a conexão SQL com base na string de conexão dinâmica
            conectar = new SqlConnection(connectionString);
            Atualiza();
        }
        public FormGenero(Genero genero)
        {
            string connectionString = DatabaseConnection.GetConnectionString();
            conectar = new SqlConnection(connectionString);

            InitializeComponent();
            this.Text = "Cadastro Genero";
            ID_GENERO = genero.id_genero;
            txtNomeGen.Text = genero.nome_genero;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            func.excluirGenero(dgvGenero, conectar);
            Atualiza();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            func.cadastrarGenero(txtNomeGen, conectar, NOME_GENERO, ID_GENERO);
            Atualiza();
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            func.limparTxts(txtNomeGen);
        }

        private void btnGerarPdf_Click(object sender, EventArgs e)
        {
            func.salvarPdf(gerarPdf);
        }

        private void FormGenero_Load(object sender, EventArgs e)
        {
            Atualiza();
        }

        private void dgvGenero_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtNomeGen.Text = dgvGenero.SelectedRows[0].Cells[1].Value.ToString();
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
                string query = "SELECT G.id_genero AS ID_GENERO, G.nome_genero AS Genero, " +
                "COUNT(L.id_livro) AS 'Livros Cadastrados' " +
                "FROM Genero G " +
                "LEFT JOIN Livro L ON G.id_genero = L.fk_id_genero_livro " +
                "GROUP BY G.id_genero, G.nome_genero";

                // Prepara o DataAdapter e preenche o DataTable
                SqlDataAdapter dados = new SqlDataAdapter(query, conectar);

                //dados = new SqlDataAdapter("SELECT id_genero AS ID_GENERO, nome_genero AS Gênero FROM Genero", conectar);
                datb = new DataTable();
                dados.Fill(datb);

                dgvGenero.DataSource = datb;
                conectar.Close();

                // Atualiza o DataGridView
                dgvGenero.Refresh();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
            }
        }

        private void txtNomeGen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloqueia a tecla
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
            PdfPCell titleCell = new PdfPCell(new Phrase("Relatório de Gêneros", FontFactory.GetFont("Arial", 24)));
            titleCell.Border = Rectangle.NO_BORDER; // Sem borda
            titleCell.HorizontalAlignment = Element.ALIGN_LEFT; // Alinhamento à esquerda
            titleCell.VerticalAlignment = Element.ALIGN_MIDDLE; // Alinhamento vertical ao meio
            headerTable.AddCell(titleCell);

            // Adicionar a imagem
            string caminhoImagem = func.caminhoImagem;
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
            PdfPTable table = new PdfPTable(dgvGenero.Columns.Count);
            foreach (DataGridViewColumn column in dgvGenero.Columns)
            {
                PdfPCell headerCell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                headerCell.BackgroundColor = new BaseColor(186, 157, 110); ;
                table.AddCell(headerCell);
            }

            foreach (DataGridViewRow row in dgvGenero.Rows)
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

        private void pnlDados_MouseEnter(object sender, EventArgs e)
        {
            
        }
    }
}
