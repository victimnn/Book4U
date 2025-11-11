using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AppBiblioteca
{
    public partial class Form3 : Form
    {

        SqlConnection conectar;
        SqlDataAdapter dados; //mostra os codigos
        SqlCommandBuilder cmd; // mostra no grid
        DataTable datb;
        Functions func = new Functions();

        Leitor leitor = new Leitor();
        Login contar = new Login();

        int ID_LEITOR;
        string NOME_LEITOR, EMAIL_LEITOR, CEL_LEITOR;
        long CPF_LEITOR;

        public Form3()
        {
            InitializeComponent();

            txtNomeLeitor.MaxLength = 50;
            txtEmailLeitor.MaxLength = 50;
            txtCelLeitor.MaxLength = 11;
            txtCpfLeitor.MaxLength = 11;

            // Obtenha a string de conexão dinamicamente
            string connectionString = DatabaseConnection.GetConnectionString();

            // Crie a conexão SQL com base na string de conexão dinâmica
            conectar = new SqlConnection(connectionString);
            Atualiza();
        }
        public Form3(Leitor leitor)
        {
            string connectionString = DatabaseConnection.GetConnectionString();
            conectar = new SqlConnection(connectionString);

            InitializeComponent();
            this.Text = "Cadastro Leitor";
            ID_LEITOR = leitor.id_leitor;
            txtNomeLeitor.Text = leitor.nome_leitor;
            txtCpfLeitor.Text = long.Parse(txtCpfLeitor.Text).ToString("CPF_LEITOR");
            txtCelLeitor.Text = leitor.cel_leitor;
            txtEmailLeitor.Text = leitor.email_leitor;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            func.cadastrarLeitor(txtCpfLeitor, txtNomeLeitor, txtCelLeitor, txtEmailLeitor, conectar, NOME_LEITOR, EMAIL_LEITOR, CEL_LEITOR, CPF_LEITOR, ID_LEITOR);
            Atualiza();
            contar.AtualizarContadores();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            func.excluirLeitor(dgvLeitores, conectar);
            Atualiza();
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            func.limparTxts(txtCpfLeitor, txtCelLeitor, txtNomeLeitor, txtEmailLeitor);
        }
        private void dgvLeitores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCpfLeitor.Text = dgvLeitores.SelectedRows[0].Cells[1].Value.ToString();
            txtNomeLeitor.Text = dgvLeitores.SelectedRows[0].Cells[2].Value.ToString();
            txtEmailLeitor.Text = dgvLeitores.SelectedRows[0].Cells[3].Value.ToString();
            txtCelLeitor.Text = dgvLeitores.SelectedRows[0].Cells[4].Value.ToString();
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
                dados = new SqlDataAdapter("select id_leitor as ID_LEITOR, cpf_leitor as 'CPF', nome_leitor as 'Nome', email_leitor as 'E-mail', cel_leitor as 'Número' from Leitor", conectar);  //classe q armazena os dados
                datb = new DataTable();                                        //cria o baguiete do bd
                dados.Fill(datb);                                              //transfere pro datatable
                dgvLeitores.DataSource = datb;
                dgvLeitores.Refresh();
                conectar.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao atualizar os dados: " + ex.Message);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void txtCpfLeitor_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNomeLeitor_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmailLeitor_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCelLeitor_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCelLeitor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloqueia a tecla
            }
        }

        private void txtEmailLeitor_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtCpfLeitor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloqueia a tecla
            }
        }

        private void txtNomeLeitor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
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
            PdfPCell titleCell = new PdfPCell(new Phrase("Relatório de Leitores", FontFactory.GetFont("Arial", 24)));
            titleCell.Border = iTextSharp.text.Rectangle.NO_BORDER; // Sem borda
            titleCell.HorizontalAlignment = Element.ALIGN_LEFT; // Alinhamento à esquerda
            titleCell.VerticalAlignment = Element.ALIGN_MIDDLE; // Alinhamento vertical ao meio
            headerTable.AddCell(titleCell);

            // Adicionar a imagem
            string caminhoImagem = @"C:\Users\victo\OneDrive\Área de Trabalho\Minha Pasta\Biblioteca\v6-novasfuncs\AppBiblioteca\Resources\PadEscuro.png"; // Ajuste o caminho da sua imagem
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
            PdfPTable table = new PdfPTable(dgvLeitores.Columns.Count);
            foreach (DataGridViewColumn column in dgvLeitores.Columns)
            {
                PdfPCell headerCell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 12, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                headerCell.BackgroundColor = new BaseColor(186, 157, 110); ;
                table.AddCell(headerCell);
            }

            foreach (DataGridViewRow row in dgvLeitores.Rows)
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
