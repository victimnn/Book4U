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
    public partial class Form4 : Form
    {

        SqlConnection conectar;
        SqlDataAdapter dados;
        SqlCommandBuilder cmd;
        DataTable datb;
        Functions func = new Functions();
        Emprestimo empre = new Emprestimo();

        Dictionary<string, int> leitores = new Dictionary<string, int>();
        Dictionary<string, int> livros = new Dictionary<string, int>();

        int ID_EMPRESTIMO;
        string DATA_EMPRE, DATA_EMPRE_DEV;

        string fk_livro, fk_leitor;


        public Form4()
        {
            InitializeComponent();
            string connectionString = DatabaseConnection.GetConnectionString();
            conectar = new SqlConnection(connectionString);
            Atualiza();
        }
        public Form4(Emprestimo empre)
        {
            InitializeComponent();
            string connectionString = DatabaseConnection.GetConnectionString();
            conectar = new SqlConnection(connectionString);

            this.Text = "Cadastro Emprestimo";
            ID_EMPRESTIMO = empre.id_emprestimo;
            cbbLeitor.Text = empre.fk_id_leitor_emprestimo.ToString();
            cbbLivro.Text = empre.fk_id_livro_emprestimo.ToString();
            txtDataEmpre.Text = empre.data_empre;

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            func.cadastrarEmprestimo(ID_EMPRESTIMO, DATA_EMPRE, DATA_EMPRE_DEV, fk_livro, fk_leitor, conectar, cbbLeitor, cbbLivro, txtDataEmpre);
            Atualiza();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            func.limparTxts(txtDataEmpre);
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            func.excluirEmprestimo(dgvEmpresttimo, conectar);
            Atualiza();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            func.salvarPdf(gerarPdf);
        }

        private void dgvEmprestimo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtDataEmpre.Text = dgvEmpresttimo.SelectedRows[0].Cells[3].Value.ToString();
        }

        public void Atualiza()
        {
            try
            {
                // Verifica e fecha a conexão caso esteja aberta
                if (conectar.State == ConnectionState.Open)
                {
                    conectar.Close();
                }

                // Abre a conexão com o banco de dados
                conectar.Open();

                // Define a consulta SQL que será usada no DataAdapter
                string query = @"  SELECT 
                                   E.id_emprestimo AS ID_EMPRE, 
                                   L.nome_livro AS Livro, 
                                   Le.nome_leitor AS Leitor, 
                                   E.data_empre AS 'Data da Retirada', 
                                   E.data_empre_dev AS 'Data da Devolução', 
                                   DATEADD(DAY, 14, E.data_empre) AS 'Devolução Esperada', CASE 
                                   WHEN E.data_empre_dev IS NULL AND DATEADD(DAY, 14, E.data_empre) >= GETDATE() 
                                   THEN DATEDIFF(DAY, GETDATE(), DATEADD(DAY, 14, E.data_empre)) ELSE 0 END AS 'Vencimento', CASE 
                                   WHEN E.data_empre_dev IS NULL AND DATEADD(DAY, 14, E.data_empre) < GETDATE() 
                                   THEN DATEDIFF(DAY, DATEADD(DAY, 14, E.data_empre), GETDATE()) ELSE 0 END AS 'Atraso', CASE 
                                   WHEN E.data_empre_dev IS NULL THEN 'Não Devolvido' 
                                   ELSE 'Devolvido' END AS Status FROM Emprestimo E INNER JOIN Leitor Le ON Le.id_leitor = E.fk_id_leitor_emprestimo INNER JOIN 
                                   Livro L ON L.id_livro = E.fk_id_livro_emprestimo;";

                // Usa o DataAdapter para preencher o DataTable com os resultados da consulta
                dados = new SqlDataAdapter(query, conectar);
                datb = new DataTable();
                dados.Fill(datb);

                // Fecha a conexão após a operação
                conectar.Close();

                // Atualiza o DataGridView com os dados recuperados
                dgvEmpresttimo.DataSource = datb;
                dgvEmpresttimo.Refresh();

                // Carrega os dados nas ComboBoxes
                CarregarDadosComboBoxLeitor();
                CarregarDadosComboBoxLivro();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao atualizar os dados: " + ex.Message);
            }
            finally
            {
                // Garante que a conexão seja fechada mesmo em caso de erro
                if (conectar.State == ConnectionState.Open)
                {
                    conectar.Close();
                }
            }
        }

        public void CarregarDadosComboBoxLeitor()
        {
            string query = "SELECT nome_leitor, id_leitor FROM Leitor";

            using (SqlConnection connection = new SqlConnection(DatabaseConnection.GetConnectionString()))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    cbbLeitor.Items.Clear();
                    leitores.Clear();

                    while (reader.Read())
                    {
                        string nomeLeitor = reader["nome_leitor"].ToString();
                        int idLeitor = (int)reader["id_leitor"];
                        cbbLeitor.Items.Add(nomeLeitor);
                        leitores.Add(nomeLeitor, idLeitor);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        public void CarregarDadosComboBoxLivro()
        {
            string query = "SELECT nome_livro, id_livro FROM Livro";

            using (SqlConnection connection = new SqlConnection(DatabaseConnection.GetConnectionString()))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    cbbLivro.Items.Clear();
                    livros.Clear();

                    while (reader.Read())
                    {
                        string nomeLivro = reader["nome_livro"].ToString();
                        int idLivro = (int)reader["id_livro"];
                        cbbLivro.Items.Add(nomeLivro);
                        livros.Add(nomeLivro, idLivro);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void cbbLivro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbLivro.SelectedItem != null)
            {
                string nomeSelecionado = cbbLivro.SelectedItem.ToString();
                if (livros.ContainsKey(nomeSelecionado))
                {
                    fk_livro = livros[nomeSelecionado].ToString(); // Garantir que o valor correto é atribuído
                }
            }
        }

        private void cbbLeitor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbLeitor.SelectedItem != null)
            {
                string nomeSelecionado = cbbLeitor.SelectedItem.ToString();
                if (leitores.ContainsKey(nomeSelecionado))
                {
                    fk_leitor = leitores[nomeSelecionado].ToString(); // Garantir que o valor correto é atribuído
                }
            }
        }

        private void txtDataEmpre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '/' && e.KeyChar != '-' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Bloqueia a tecla
            }
        }

        public void gerarPdf(string caminho)
        {
            // Configurações iniciais do documento PDF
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
            PdfPCell titleCell = new PdfPCell(new Phrase("Relatório de Emprestimos", FontFactory.GetFont("Arial", 24)));
            titleCell.Border = iTextSharp.text.Rectangle.NO_BORDER; // Sem borda
            titleCell.HorizontalAlignment = Element.ALIGN_LEFT; // Alinhamento à esquerda
            titleCell.VerticalAlignment = Element.ALIGN_MIDDLE; // Alinhamento vertical ao meio
            headerTable.AddCell(titleCell);

            // Adicionar a imagem
            string caminhoImagem = @"C:\Users\victo\OneDrive\Área de Trabalho\Minha Pasta\Biblioteca\v6-novasfuncs\AppBiblioteca\Resources\PadEscuro.png";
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
            PdfPTable table = new PdfPTable(dgvEmpresttimo.Columns.Count);
            table.WidthPercentage = 100; // Aumentar a largura da tabela

            // Adicionar cabeçalhos de colunas
            foreach (DataGridViewColumn column in dgvEmpresttimo.Columns)
            {
                PdfPCell headerCell = new PdfPCell(new Phrase(column.HeaderText, FontFactory.GetFont("Arial", 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE)));
                headerCell.BackgroundColor = new BaseColor(186, 157, 110);
                headerCell.Padding = 5f; // Adicionar padding aos cabeçalhos
                headerCell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(headerCell);
            }

            // Adicionar os dados das células
            foreach (DataGridViewRow row in dgvEmpresttimo.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Visible)
                    {
                        string cellValue = cell.Value?.ToString() ?? string.Empty;

                        // Verifica se o valor da célula é uma data
                        if (cell.Value is DateTime)
                        {
                            // Formata a data para exibir apenas a parte da data, sem horas
                            cellValue = ((DateTime)cell.Value).ToString("dd/MM/yyyy");
                        }

                        PdfPCell dataCell = new PdfPCell(new Phrase(cellValue, FontFactory.GetFont("Arial", 9)));
                        dataCell.HorizontalAlignment = Element.ALIGN_LEFT; // Alinhar o texto das células à esquerda
                        dataCell.Padding = 5f; // Adicionar padding nas células de dados
                        table.AddCell(dataCell);
                    }
                }
            }

            // Adicionar a tabela de dados ao documento
            doc.Add(table);

            // Fechar o documento
            doc.Close();

            System.Diagnostics.Process.Start(new ProcessStartInfo
            {
                FileName = caminho,
                UseShellExecute = true // Permite que o sistema escolha o aplicativo padrão para abrir o arquivo
            });
        }



        private void btnDevolver_Click(object sender, EventArgs e)
        {
            // Verificar se um empréstimo está selecionado
            if (dgvEmpresttimo.SelectedRows.Count > 0)
            {
                // Pegar o ID do empréstimo selecionado na DataGridView
                int idEmprestimo = Convert.ToInt32(dgvEmpresttimo.SelectedRows[0].Cells["ID_EMPRE"].Value);

                // Abrir a conexão com o banco de dados
                try
                {
                    if (conectar.State == ConnectionState.Closed)
                    {
                        conectar.Open();
                    }

                    // Comando SQL para atualizar a data de devolução para a data atual
                    string query = "UPDATE Emprestimo SET data_empre_dev = @dataDevolucao WHERE id_emprestimo = @idEmprestimo";

                    // Criação do comando SQL
                    using (SqlCommand cmd = new SqlCommand(query, conectar))
                    {
                        // Passar os parâmetros
                        cmd.Parameters.AddWithValue("@dataDevolucao", DateTime.Now); // Data atual
                        cmd.Parameters.AddWithValue("@idEmprestimo", idEmprestimo);  // ID do empréstimo selecionado

                        // Executar o comando
                        cmd.ExecuteNonQuery();
                    }

                    // Informar o usuário que a devolução foi registrada
                    MessageBox.Show("Devolução registrada com sucesso!");

                    // Atualizar a DataGridView para refletir as alterações
                    Atualiza();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao registrar a devolução: " + ex.Message);
                }
                finally
                {
                    // Fechar a conexão
                    if (conectar.State == ConnectionState.Open)
                    {
                        conectar.Close();
                    }
                }
            }
            else
            {
                // Se nenhum empréstimo estiver selecionado
                MessageBox.Show("Por favor, selecione um empréstimo para devolver.");
            }
            Atualiza();
        }

    }
}
