using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace enem_bb2._0
{
    public partial class login : Form
    {
        string conexaoString = "server=localhost;database=Enem_bb;uid=root;pwd=;";

        public login()
        {
            InitializeComponent();
        }

        private void login01_Click(object sender, EventArgs e)
        {
            // Verifica se Nome (textBox1) e CPF (textBox02) foram preenchidos
            // (Se a caixinha do nome se chamar textBox01, basta trocar textBox1 abaixo para textBox01)
            if (string.IsNullOrWhiteSpace(textBox01.Text) || string.IsNullOrWhiteSpace(textBox02.Text))
            {
                MessageBox.Show("Preencha o Nome e o CPF para entrar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conexao = new MySqlConnection(conexaoString))
            {
                try
                {
                    conexao.Open();

                    // Busca no banco um aluno com esse NOME e esse CPF exatos
                    string query = "SELECT COUNT(*) FROM aluno WHERE nome = @nome AND cpf = @cpf";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexao))
                    {
                        cmd.Parameters.AddWithValue("@nome", textBox01.Text.Trim());
                        cmd.Parameters.AddWithValue("@cpf", textBox02.Text.Trim());

                        int encontrou = Convert.ToInt32(cmd.ExecuteScalar());

                        if (encontrou > 0)
                        {
                            MessageBox.Show("Login realizado com sucesso! Bem-vindo!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            principal telaprincipal = new principal();
                            telaprincipal.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Nome ou CPF incorretos, ou aluno não cadastrado!", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao conectar no banco: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}