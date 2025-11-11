using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using System;

namespace AppBiblioteca
{
    public class Functions
    {

        //PDF FUNCTIONS

        public void salvarPdf(Action<string> gerarPdf)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*";
                saveFileDialog.Title = "Salvar arquivo PDF";
                saveFileDialog.FileName = "relatorio.pdf"; // Nome padrão

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    gerarPdf(saveFileDialog.FileName); // Passa o caminho escolhido pelo usuário
                }
            }
        }

        public string caminhoImagem = "";


        //EXCLUIR FUNCTIONS------------------------------------------------------------------------------------------
        //AUTOR
        string tentar = "Cadastro Efetuado com Sucesso!";
        string katchau = "Conexão ao BD não efetuada!";

        public void excluirAutor(DataGridView dgvAutor, SqlConnection conectar)
        {
            if (dgvAutor.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nenhum Autor selecionado para Exclusão.");
                return;
            }
            // Confirmar exclusão dos gêneros selecionados
            DialogResult resp = MessageBox.Show("Tem certeza que deseja excluir os autores selecionados?", "Atenção", MessageBoxButtons.YesNo);
            if (resp != DialogResult.Yes) { return; }
            try
            {
                // Fecha a conexão se estiver aberta
                if (conectar.State == ConnectionState.Open) { conectar.Close(); }

                conectar.Open();
                
                // Loop através de todas as linhas selecionadas no DataGridView
                foreach (DataGridViewRow row in dgvAutor.SelectedRows)
                {
                    int idAutor = (int)row.Cells["ID_AUTOR"].Value;
                    // Verifica se existem livros associados ao gênero
                    SqlCommand verificarLivros = new SqlCommand("SELECT COUNT(*) FROM Livro WHERE fk_id_autor_livro = @id_autor", conectar);
                    verificarLivros.Parameters.AddWithValue("@id_autor", idAutor);

                    int quantidadeLivros = (int)verificarLivros.ExecuteScalar();

                    if (quantidadeLivros > 0)
                    {
                        MessageBox.Show("Este autor possui livros cadastrados. Exclua os livros antes de excluir o gênero.");
                        return;  // Sai do loop se algum gênero tiver livros associados
                    }

                    // Excluir o gênero
                    SqlCommand excluirAutor = new SqlCommand("DELETE FROM Autor WHERE id_autor = @id_autor", conectar);
                    excluirAutor.Parameters.AddWithValue("@id_autor", idAutor);
                    excluirAutor.ExecuteNonQuery();
                }
                conectar.Close();
                MessageBox.Show("Autores excluídos com sucesso!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao excluir o(s) Autor(es): " + ex.Message);
            }
            finally
            {
                // Garantir que a conexão seja fechada após a operação
                if (conectar.State == ConnectionState.Open)
                {
                    conectar.Close();
                }
            }
        }

        //GÊNERO===========================================================================================

        public void excluirGenero(DataGridView dgvGenero, SqlConnection conectar)
        {
            if (dgvGenero.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nenhum gênero selecionado para Exclusão.");
                return;
            }

            // Confirmar exclusão dos gêneros selecionados
            DialogResult resp = MessageBox.Show("Tem certeza que deseja excluir os gêneros selecionados?", "Atenção", MessageBoxButtons.YesNo);
            if (resp != DialogResult.Yes) { return; }
            try
            {
                // Fecha a conexão se estiver aberta
                if (conectar.State == ConnectionState.Open) { conectar.Close(); }
                conectar.Open();

                // Loop através de todas as linhas selecionadas no DataGridView
                foreach (DataGridViewRow row in dgvGenero.SelectedRows)
                {
                    int idGenero = (int)row.Cells["ID_GENERO"].Value;

                    // Verifica se existem livros associados ao gênero
                    SqlCommand verificarLivros = new SqlCommand("SELECT COUNT(*) FROM Livro WHERE fk_id_genero_livro = @id_genero", conectar);
                    verificarLivros.Parameters.AddWithValue("@id_genero", idGenero);

                    int quantidadeLivros = (int)verificarLivros.ExecuteScalar();

                    if (quantidadeLivros > 0)
                    {
                        MessageBox.Show("Este gênero possui livros cadastrados. Exclua os livros antes de excluir o gênero.");
                        return;  // Sai do loop se algum gênero tiver livros associados
                    }

                    // Excluir o gênero
                    SqlCommand excluirGenero = new SqlCommand("DELETE FROM Genero WHERE id_genero = @id_genero", conectar);
                    excluirGenero.Parameters.AddWithValue("@id_genero", idGenero);
                    excluirGenero.ExecuteNonQuery();
                }
                conectar.Close();
                MessageBox.Show("Gêneros excluídos com sucesso!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao excluir o(s) gênero(s): " + ex.Message);
            }
            finally
            {
                // Garantir que a conexão seja fechada após a operação
                if (conectar.State == ConnectionState.Open)
                {
                    conectar.Close();
                }
            }
        }

        //LEITOR==============================================================

        public void excluirLeitor(DataGridView dgvLeitores, SqlConnection conectar)
        {
            if (dgvLeitores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nenhum leitor selecionado para Exclusão.");
                return;
            }
            DialogResult resp = MessageBox.Show("Tem certeza que deseja excluir os leitores selecionados?", "Atenção", MessageBoxButtons.YesNo);
            if (resp != DialogResult.Yes) { return; }
                try
                {
                    if (conectar.State == ConnectionState.Open) { conectar.Close(); }

                      conectar.Open();
                    // Loop através de todas as linhas selecionadas no DataGridView
                    foreach (DataGridViewRow row in dgvLeitores.SelectedRows)
                    {
                        int idLeitor = (int)row.Cells["ID_LEITOR"].Value;
    
                        SqlCommand excluirLeitor = new SqlCommand("DELETE FROM Leitor WHERE id_leitor = @id_leitor", conectar);
                        excluirLeitor.Parameters.AddWithValue("@id_leitor", idLeitor);
                        excluirLeitor.ExecuteNonQuery();
                    }

                conectar.Close();
                MessageBox.Show("Leitores excluídos com sucesso!");
                }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Erro ao excluir o(s) leitor(es): " + ex.Message);
                    }
        }

        //LIVRO======================================

        public void excluitLivro(DataGridView dgvLivros, SqlConnection conectar)
        {
            if (dgvLivros.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nenhum livro selecionado para Exclusão.");
                return;
            }
            DialogResult resp = MessageBox.Show("Tem certeza que deseja excluir os livros selecionados?", "Atenção", MessageBoxButtons.YesNo);
            if (resp != DialogResult.Yes) { return; }
            try
            {
                if (conectar.State == ConnectionState.Open) { conectar.Close(); }

                conectar.Open();
                // Loop através de todas as linhas selecionadas no DataGridView
                foreach (DataGridViewRow row in dgvLivros.SelectedRows)
                {
                    int idLivro = (int)row.Cells["ID_LIVRO"].Value;

                    SqlCommand excluirLeitor = new SqlCommand("DELETE FROM Livro WHERE id_livro = @id_livro", conectar);
                    excluirLeitor.Parameters.AddWithValue("@id_livro", idLivro);
                    excluirLeitor.ExecuteNonQuery();
                }

                conectar.Close();
                MessageBox.Show("Livros excluídos com sucesso!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao excluir o(s) livro(s): " + ex.Message);
            }
        }

        //EMPRÉSTIMO===========================================================================================

        public void excluirEmprestimo(DataGridView dgvEmpresttimo, SqlConnection conectar)
        {
            if (dgvEmpresttimo.SelectedRows.Count == 0)
            {
                MessageBox.Show("Nenhum emprestimo selecionado para Exclusão.");
                return;
            }
            DialogResult resp = MessageBox.Show("Tem certeza que deseja excluir os emprestimos selecionados?", "Atenção", MessageBoxButtons.YesNo);
            if (resp != DialogResult.Yes) { return; }
            try
            {
                if (conectar.State == ConnectionState.Open) { conectar.Close(); }

                conectar.Open();
                // Loop através de todas as linhas selecionadas no DataGridView
                foreach (DataGridViewRow row in dgvEmpresttimo.SelectedRows)
                {
                    int idEmpre = (int)row.Cells["ID_EMPRE"].Value;

                    SqlCommand excluirEmpre = new SqlCommand("DELETE FROM Emprestimo WHERE id_emprestimo = @id_emprestimo", conectar);
                    excluirEmpre.Parameters.AddWithValue("@id_emprestimo", idEmpre);
                    excluirEmpre.ExecuteNonQuery();
                }

                conectar.Close();
                MessageBox.Show("Emprestimos excluídos com sucesso!");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erro ao excluir o(s) emprestimo(s): " + ex.Message);
            }
        }

        //CADASTRO---------------------------------------------------------------------------------------
        //AUTOR

        public void cadastrarAutor(Guna2TextBox txtNomeAutor, Guna2TextBox txtNacionalidade, SqlConnection conectar, string NOME_AUTOR, string NACIONALIDADE_AUTOR, int ID_AUTOR)
        {
            if (txtNomeAutor.Text == "" || txtNacionalidade.Text == "")
            {
                MessageBox.Show("Algum campo não foi preenchido.", "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                NOME_AUTOR = txtNomeAutor.Text;
                NACIONALIDADE_AUTOR = txtNacionalidade.Text;

                if (conectar.State == ConnectionState.Open) { conectar.Close(); }

                try
                {
                    conectar.Open();
                    SqlCommand cadastrar = new SqlCommand();

                    if (ID_AUTOR == 0)
                    {
                        cadastrar.CommandText = "INSERT INTO Autor (nome_autor, nacionalidade_autor) VALUES(@nome_autor, @nacionalidade_autor)";
                        cadastrar.Parameters.AddWithValue("@id_autor", ID_AUTOR);
                        cadastrar.Parameters.AddWithValue("@nome_autor", NOME_AUTOR);
                        cadastrar.Parameters.AddWithValue("@nacionalidade_autor", NACIONALIDADE_AUTOR);
                    }
                    else
                    {
                        cadastrar.CommandText = $"UPDATE Autor SET nome_autor = @nome_autor, nacionalidade_autor = @nacionalidade_autor WHERE id_autor = @id_autor";
                        cadastrar.Parameters.AddWithValue("@id_autor", ID_AUTOR);
                        cadastrar.Parameters.AddWithValue("@nome_autor", NOME_AUTOR);
                        cadastrar.Parameters.AddWithValue("@nacionalidade_autor", NACIONALIDADE_AUTOR);
                    }
                    cadastrar.Connection = conectar;

                    cadastrar.ExecuteNonQuery();
                    conectar.Close();

                    MessageBox.Show(tentar);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(katchau + ex.Message);
                }
            }
        }

        //GENERO-----------------------------------------------

        public void cadastrarGenero(Guna2TextBox txtNomeGen , SqlConnection conectar, string NOME_GENERO, int ID_GENERO)
        {
            if (txtNomeGen.Text == "")
            {
                MessageBox.Show("Algum campo não foi preenchido.", "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                NOME_GENERO = txtNomeGen.Text;

                if (conectar.State == ConnectionState.Open) { conectar.Close(); }

                try
                {
                    conectar.Open();
                    SqlCommand cadastrar = new SqlCommand();

                    if (ID_GENERO == 0)
                    {
                        cadastrar.CommandText = "INSERT INTO Genero (nome_genero) VALUES(@nome_genero)";
                        cadastrar.Parameters.AddWithValue("@id_genero", ID_GENERO);
                        cadastrar.Parameters.AddWithValue("@nome_genero", NOME_GENERO);
                    }
                    else
                    {
                        cadastrar.CommandText = $"UPDATE Genero SET nome_genero = @nome_genero WHERE id_genero = @id_genero";
                        cadastrar.Parameters.AddWithValue("@id_genero", ID_GENERO);
                        cadastrar.Parameters.AddWithValue("@nome_genero", NOME_GENERO);
                    }
                    cadastrar.Connection = conectar;

                    cadastrar.ExecuteNonQuery();
                    conectar.Close();

                    MessageBox.Show(tentar);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(katchau + ex.Message);
                }
            }
        }

        //LEITOR

        public void cadastrarLeitor(Guna2TextBox txtCpfLeitor, Guna2TextBox txtNomeLeitor, Guna2TextBox txtEmailLeitor, Guna2TextBox txtCelLeitor, SqlConnection conectar, string NOME_LEITOR, string EMAIL_LEITOR, string CEL_LEITOR, long CPF_LEITOR, int ID_LEITOR)
        {
            if (txtCpfLeitor.Text == "" || txtNomeLeitor.Text == "" || txtEmailLeitor.Text == "" || txtCelLeitor.Text == "")
            {
                MessageBox.Show("Algum campo não foi preenchido.", "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            } else
            {
                CPF_LEITOR = long.Parse(txtCpfLeitor.Text);
                NOME_LEITOR = txtNomeLeitor.Text;
                EMAIL_LEITOR = txtEmailLeitor.Text;
                CEL_LEITOR = txtCelLeitor.Text;

                if (conectar.State == ConnectionState.Open) { conectar.Close(); }

                try
                {
                    conectar.Open();
                    SqlCommand cadastrar = new SqlCommand();

                    if (ID_LEITOR == 0)
                    {
                        cadastrar.CommandText = "INSERT INTO Leitor (nome_leitor, email_leitor, cpf_leitor, cel_leitor) VALUES(@nome_leitor, @email_leitor, @cpf_leitor, @cel_leitor)";
                        cadastrar.Parameters.AddWithValue("@nome_leitor", NOME_LEITOR);
                        cadastrar.Parameters.AddWithValue("@email_leitor", EMAIL_LEITOR);
                        cadastrar.Parameters.AddWithValue("@cpf_leitor", CPF_LEITOR);
                        cadastrar.Parameters.AddWithValue("@cel_leitor", CEL_LEITOR);
                    }
                    else
                    {
                        cadastrar.CommandText = "update Leitor set nome_leitor= '" + txtNomeLeitor.Text + "', '" + txtEmailLeitor.Text + "', '" + txtCpfLeitor.Text + "', '" + txtCelLeitor.Text + "' Where ID_LEITOR= " + ID_LEITOR;

                        ID_LEITOR = 0;
                    }
                    cadastrar.Connection = conectar;

                    cadastrar.ExecuteNonQuery();

                    conectar.Close();

                    MessageBox.Show("Cadastro Efetuado com Sucesso!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Conexão ao BD não efetuada!" + Convert.ToString(ex));
                }
            }
        }

        //LIVRO

        public void cadastrarLivro(string NOME_LIVRO, long ISBN_LIVRO, string TEMPO_LIVRO, string fk_genero, string fk_autor, int ID_LIVRO, SqlConnection conectar, Guna2TextBox txtIsbn, Guna2TextBox txtNomeLivro, Guna2ComboBox txtAutorLivro, Guna2ComboBox txtGenero, Guna2TextBox txtTempoLivro)
        {
            if (txtIsbn.Text == "" || txtNomeLivro.Text == "" || txtAutorLivro.Text == "" || txtGenero.Text == "" || txtTempoLivro.Text == "")
            {
                MessageBox.Show("Algum campo não foi preenchido.", "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                ISBN_LIVRO = long.Parse(txtIsbn.Text);
                NOME_LIVRO = txtNomeLivro.Text;
                TEMPO_LIVRO = txtTempoLivro.Text;

                // Certifique-se que o autor e o gênero foram selecionados
                if (fk_autor == null || fk_genero == null)
                {
                    MessageBox.Show("Selecione um autor e um gênero válidos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    conectar.Open();
                    SqlCommand cadastrar = new SqlCommand();
                    if (ID_LIVRO == 0)
                    {
                        cadastrar.CommandText = "INSERT INTO Livro (nome_livro, fk_id_autor_livro, fk_id_genero_livro, isbn_livro, tempo_livro) VALUES(@nome_livro, @fk_id_autor_livro, @fk_id_genero_livro, @isbn_livro, @tempo_livro)";
                        cadastrar.Parameters.AddWithValue("@nome_livro", NOME_LIVRO);
                        cadastrar.Parameters.AddWithValue("@fk_id_autor_livro", fk_autor);
                        cadastrar.Parameters.AddWithValue("@fk_id_genero_livro", fk_genero);
                        cadastrar.Parameters.AddWithValue("@isbn_livro", ISBN_LIVRO);
                        cadastrar.Parameters.AddWithValue("@tempo_livro", TEMPO_LIVRO);
                    }
                    else
                    {
                        cadastrar.CommandText = "UPDATE Livro SET nome_livro = @nome_livro, fk_id_autor_livro = @fk_id_autor_livro, fk_id_genero_livro = @fk_id_genero_livro, isbn_livro = @isbn_livro, tempo_livro = @tempo_livro WHERE id_livro = @id_livro";
                        cadastrar.Parameters.AddWithValue("@id_livro", ID_LIVRO);
                        cadastrar.Parameters.AddWithValue("@nome_livro", NOME_LIVRO);
                        cadastrar.Parameters.AddWithValue("@fk_id_autor_livro", fk_autor);
                        cadastrar.Parameters.AddWithValue("@fk_id_genero_livro", fk_genero);
                        cadastrar.Parameters.AddWithValue("@isbn_livro", ISBN_LIVRO);
                        cadastrar.Parameters.AddWithValue("@tempo_livro", TEMPO_LIVRO);
                    }
                    cadastrar.Connection = conectar;
                    cadastrar.ExecuteNonQuery();
                    conectar.Close();
                    MessageBox.Show("Cadastro Efetuado com Sucesso!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Erro ao conectar ao banco de dados: " + ex.Message);
                }
            }
        }

        //EMPRÉSTIMO===========================================================================================

        public void cadastrarEmprestimo(int ID_EMPRESTIMO, string DATA_EMPRE, string DATA_EMPRE_DEV, string fk_livro, string fk_leitor, SqlConnection conectar, Guna2ComboBox cbbLeitor, Guna2ComboBox cbbLivro, Guna2TextBox txtDataEmpre)
        {
            if (txtDataEmpre.Text == "")
            {
                MessageBox.Show("Algum campo não foi preenchido.", "Atenção!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DATA_EMPRE = txtDataEmpre.Text;

                // Certifique-se que o autor e o gênero foram selecionados
                if (fk_leitor == null || fk_livro == null)
                {
                    MessageBox.Show("Selecione um livro e um leitor válidos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    conectar.Open();
                    SqlCommand cadastrar = new SqlCommand();

                    if (ID_EMPRESTIMO == 0)
                    {
                        cadastrar.CommandText = "INSERT INTO Emprestimo (data_empre, data_empre_dev, fk_id_livro_emprestimo, fk_id_leitor_emprestimo) VALUES(@data_empre, null, @fk_id_livro_emprestimo, @fk_id_leitor_emprestimo)";
                        cadastrar.Parameters.AddWithValue("@data_empre", DATA_EMPRE);;
                        cadastrar.Parameters.AddWithValue("@fk_id_livro_emprestimo", fk_livro);
                        cadastrar.Parameters.AddWithValue("@fk_id_leitor_emprestimo", fk_leitor);
                    }
                    else
                    {
                        cadastrar.CommandText = "UPDATE Emprestimo SET data_empre = @data_empre, data_empre_dev = @data_empre_dev, fk_id_livro_emprestimo = @fk_id_livro_emprestimo, fk_id_leitor_emprestimo = @fk_id_leitor_emprestimo WHERE id_emprestimo = @id_emprestimo";
                        cadastrar.Parameters.AddWithValue("@id_emprestimo", ID_EMPRESTIMO);
                        cadastrar.Parameters.AddWithValue("@data_empre", DATA_EMPRE);
                        cadastrar.Parameters.AddWithValue("@data_empre_dev", DATA_EMPRE_DEV);
                        cadastrar.Parameters.AddWithValue("@fk_id_livro_emprestimo", fk_livro);
                        cadastrar.Parameters.AddWithValue("@fk_id_leitor_emprestimo", fk_leitor);
                    }
                    cadastrar.Connection = conectar;
                    cadastrar.ExecuteNonQuery();
                    conectar.Close();
                    MessageBox.Show("Cadastro Efetuado com Sucesso!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Erro ao conectar ao banco de dados: " + ex.Message);
                }
            }
        }

        //FUNCTION LIMPAR
        public void limparTxts(params Guna2TextBox[] textBoxes)
        {
            foreach (var textBox in textBoxes)
            {
                textBox.Text = "";
            }

            if (textBoxes.Length > 0)
            {
                textBoxes[0].Focus(); // Foca no primeiro TextBox após a limpeza
            }
        }

    }
}
