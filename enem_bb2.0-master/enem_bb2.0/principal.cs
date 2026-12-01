using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace enem_bb2._0
{
    public partial class principal : Form
    {
        string conexaoString = "server=localhost;database=Enem_bb;uid=root;pwd=;";

        public principal()
        {
            InitializeComponent();

            // Configura a tabela para mostrar as colunas certinhas
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Columns.Clear();
            listView1.Columns.Add("ID", 40);
            listView1.Columns.Add("Nome", 120);
            listView1.Columns.Add("CPF", 100);
            listView1.Columns.Add("E-mail", 120);
            listView1.Columns.Add("Telefone", 90);
            listView1.Columns.Add("Turno", 80);
        }

        // --- BOTÃO LISTAR ---
        private void listar_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();

            using (MySqlConnection conexao = new MySqlConnection(conexaoString))
            {
                try
                {
                    conexao.Open();
                    string query = "SELECT id, nome, cpf, email, telefone, turno FROM aluno";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexao))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListViewItem linha = new ListViewItem(reader["id"].ToString());
                                linha.SubItems.Add(reader["nome"].ToString());
                                linha.SubItems.Add(reader["cpf"].ToString());
                                linha.SubItems.Add(reader["email"].ToString());
                                linha.SubItems.Add(reader["telefone"].ToString());
                                linha.SubItems.Add(reader["turno"].ToString());

                                listView1.Items.Add(linha);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        // --- BOTÃO EXCLUIR (Por ID) ---
        private void excluir_Click(object sender, EventArgs e)
        {
            string id = textBox001 != null ? textBox001.Text.Trim() : "";

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Digite o ID do aluno na caixinha!");
                return;
            }

            using (MySqlConnection conexao = new MySqlConnection(conexaoString))
            {
                try
                {
                    conexao.Open();
                    string query = "DELETE FROM aluno WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexao))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Excluído com sucesso!");
                        listar_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        // --- BOTÃO ATUALIZAR (Altera o Turno usando o ID) ---
        private void atualizar_Click(object sender, EventArgs e)
        {
            // textBox001 = Novo Turno | textBox002 = ID do Aluno
            string novoTurno = textBox3 != null ? textBox3.Text.Trim() : "";
            string id = textBox002 != null ? textBox002.Text.Trim() : "";

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Digite o ID do aluno na caixinha!");
                return;
            }

            using (MySqlConnection conexao = new MySqlConnection(conexaoString))
            {
                try
                {
                    conexao.Open();
                    string query = "UPDATE aluno SET turno = @turno WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexao))
                    {
                        cmd.Parameters.AddWithValue("@turno", novoTurno);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Turno atualizado com sucesso!");
                        listar_Click(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }
    }
}