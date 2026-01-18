using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Sistema_de_Gerenciamento_de_Loja
{
    public partial class Clientes : Form
    {
        public Clientes()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Clientes telaCliente = new Clientes();
            telaCliente.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Equipamento telaItens = new Equipamento();
            telaItens.Show();
            this.Hide(); // ou this.Close() se quiser encerrar o menu atual
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Equipamento telaItens = new Equipamento();
            telaItens.Show();
            this.Hide(); // ou this.Close() se quiser encerrar o menu atual
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Clientes telaCliente = new Clientes();
            telaCliente.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do formulário de login
            Login telaLogin = new Login();
            telaLogin.Show();

            // Fecha ou esconde o menu atual
            this.Close(); // ou this.Hide()
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do formulário de login
            Login telaLogin = new Login();
            telaLogin.Show();

            // Fecha ou esconde o menu atual
            this.Close(); // ou this.Hide()
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Categorias telaCategoria = new Categorias();
            telaCategoria.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Cobranca telaCobranca = new Cobranca();
            telaCobranca.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Cobranca telaCobranca = new Cobranca();
            telaCobranca.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Categorias telaCategoria = new Categorias();
            telaCategoria.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Encerra o programa completamente
        }

        private void Clientes_Load(object sender, EventArgs e)
        {

        }




        private void BtnAdicionarCliente_Click(object sender, EventArgs e)
        {
            // Validação dos campos
            if (CaixaDeTextoNomeCliente.Text == "")
            {
                MessageBox.Show("Obrigatório informar o campo nome.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CaixaDeTextoNomeCliente.Focus();
                return;
            }
            else if (mtbCPF.Text == "")
            {
                MessageBox.Show("Obrigatório informar o campo CPF.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mtbCPF.Focus();
                return;
            }

            // Captura dos dados digitados
            string nomeCliente = CaixaDeTextoNomeCliente.Text;
            string cpfCliente = mtbCPF.Text;

            // String de conexão com o banco de dados
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI";

            // Inserção no banco de dados
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Cliente (nm_Cliente, no_CPF) VALUES (@nome, @cpf)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nome", nomeCliente);
                cmd.Parameters.AddWithValue("@cpf", cpfCliente);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cliente adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpa os campos após salvar
                    CaixaDeTextoNomeCliente.Text = "";
                    mtbCPF.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao adicionar cliente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void mtbCPF_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }


        private void BtnExcluirCliente_Click(object sender, EventArgs e)
        {
            string cpfCliente = mtbCPF.Text;

            if (cpfCliente == "")
            {
                MessageBox.Show("Informe o CPF do cliente que deseja excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtbCPF.Focus();
                return;
            }

            DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja excluir este cliente?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacao != DialogResult.Yes)
                return;

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Cliente WHERE no_CPF = @cpf";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cpf", cpfCliente);

                try
                {
                    conn.Open();
                    int linhasAfetadas = cmd.ExecuteNonQuery();

                    if (linhasAfetadas > 0)
                    {
                        MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        mtbCPF.Text = "";
                        CaixaDeTextoNomeCliente.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Nenhum cliente encontrado com esse CPF.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir cliente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEditarCliente_Click(object sender, EventArgs e)
        {
            string cpfCliente = mtbCPF.Text;
            string novoNome = CaixaDeTextoNomeCliente.Text;

            if (cpfCliente == "")
            {
                MessageBox.Show("Informe o CPF do cliente que deseja editar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mtbCPF.Focus();
                return;
            }

            if (novoNome == "")
            {
                MessageBox.Show("Informe o novo nome do cliente.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CaixaDeTextoNomeCliente.Focus();
                return;
            }

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Cliente SET nm_Cliente = @nome WHERE no_CPF = @cpf";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nome", novoNome);
                cmd.Parameters.AddWithValue("@cpf", cpfCliente);

                try
                {
                    conn.Open();
                    int linhasAfetadas = cmd.ExecuteNonQuery();

                    if (linhasAfetadas > 0)
                    {
                        MessageBox.Show("Cliente atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CaixaDeTextoNomeCliente.Text = "";
                        mtbCPF.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Nenhum cliente encontrado com esse CPF.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao editar cliente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica se a linha clicada é válida
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dataGridView1.Rows[e.RowIndex];

                // Preenche os campos com os dados da linha
                CaixaDeTextoNomeCliente.Text = linha.Cells["nm_Cliente"].Value.ToString();
                mtbCPF.Text = linha.Cells["no_CPF"].Value.ToString();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Captura o nome digitado no TextBox de busca
            string nomeBusca = txtConsultarCliente.Text.Trim();

            // String de conexão com o banco de dados
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI";

            // Consulta SQL usando a view vw_Cliente
            string query;

            if (string.IsNullOrEmpty(nomeBusca))
            {
                // Se o campo estiver vazio, traz todos os clientes
                query = "SELECT * FROM vw_Cliente";
            }
            else
            {
                // Se tiver nome, filtra por LIKE
                query = "SELECT * FROM vw_Cliente WHERE nm_Cliente LIKE @nome";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);

                    if (!string.IsNullOrEmpty(nomeBusca))
                    {
                        cmd.Parameters.AddWithValue("@nome", nomeBusca + "%");

                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao consultar cliente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CaixaDeTextoNomeCliente_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

