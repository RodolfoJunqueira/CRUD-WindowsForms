using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Gerenciamento_de_Loja
{
    public partial class Equipamento : Form
    {
        public Equipamento()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do formulário de login
            Login telaLogin = new Login();
            telaLogin.Show();

            // Fecha ou esconde o menu atual
            this.Close(); // ou this.Hide()
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Itens_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Validação dos campos
            if (CaixaDeTextoNomeEquipamento.Text == "")
            {
                MessageBox.Show("Obrigatório informar o campo nome.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CaixaDeTextoNomeEquipamento.Focus();
                return;
            }
            else if (mtbEquipamento.Text == "")
            {
                MessageBox.Show("Obrigatório informar o campo estoque.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mtbEquipamento.Focus();
                return;
            }

            // Conversão do estoque
            int estoque;
            if (!int.TryParse(mtbEquipamento.Text, out estoque))
            {
                MessageBox.Show("O campo estoque deve ser um número inteiro.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                mtbEquipamento.Focus();
                return;
            }

            // Captura dos dados digitados
            string nomeItem = CaixaDeTextoNomeEquipamento.Text;

            // String de conexão com o banco de dados
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI";

            // Inserção no banco de dados
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Equipamento (nm_Equipamento, qt_Estoque) VALUES (@item, @equipamento)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@item", nomeItem);
                cmd.Parameters.AddWithValue("@equipamento", estoque);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Equipamento adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpa os campos após salvar
                    CaixaDeTextoNomeEquipamento.Text = "";
                    mtbEquipamento.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao adicionar equipamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Cria uma nova instância do formulário de login
            Login telaLogin = new Login();
            telaLogin.Show();

            // Fecha ou esconde o menu atual
            this.Close(); // ou this.Hide()
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Encerra o programa completamente
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Equipamento telaItens = new Equipamento();
            telaItens.Show();
            this.Hide(); // ou this.Close() se quiser encerrar o menu atual
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Categorias telaCategoria = new Categorias();
            telaCategoria.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Categorias telaCategoria = new Categorias();
            telaCategoria.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Equipamento telaItens = new Equipamento();
            telaItens.Show();
            this.Hide(); // ou this.Close() se quiser encerrar o menu atual
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Clientes telaCliente = new Clientes();
            telaCliente.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Clientes telaCliente = new Clientes();
            telaCliente.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Cobranca telaCobranca = new Cobranca();
            telaCobranca.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Cobranca telaCobranca = new Cobranca();
            telaCobranca.Show();
            this.Hide();
        }

        private void BtnEditarItem_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Garante que o clique é em uma linha válida
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Preenche as caixas de texto com os valores da linha selecionada
                CaixaDeTextoNomeEquipamento.Text = row.Cells["nm_Equipamento"].Value.ToString();
                mtbEquipamento.Text = row.Cells["qt_Estoque"].Value.ToString();
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void CaixaDeTextoPreco_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void BtnEcluirEquipamento_Click(object sender, EventArgs e)
        {
            {
                // Validação do campo de código
                if (string.IsNullOrWhiteSpace(CaixaDeTextoNomeEquipamento.Text))
                {
                    MessageBox.Show("Informe o código do equipamento que deseja excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CaixaDeTextoNomeEquipamento.Focus();
                    return;
                }

                // Conversão segura para inteiro
                if (!int.TryParse(CaixaDeTextoNomeEquipamento.Text.Trim(), out int codigo))
                {
                    MessageBox.Show("Código inválido. Digite apenas números.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CaixaDeTextoNomeEquipamento.Focus();
                    return;
                }

                // Confirmação do usuário
                DialogResult confirmacao = MessageBox.Show(
                    "Tem certeza que deseja excluir este equipamento?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacao != DialogResult.Yes)
                    return;

                // Conexão e exclusão no banco de dados
                string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI";
                string query = "DELETE FROM Equipamento WHERE cd_Equipamento = @codigo";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@codigo", codigo);

                    try
                    {
                        conn.Open();
                        int linhasAfetadas = cmd.ExecuteNonQuery();

                        if (linhasAfetadas > 0)
                        {
                            MessageBox.Show("Equipamento excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CaixaDeTextoNomeEquipamento.Text = "";
                            mtbEquipamento.Text = "";
                        }
                        else
                        {
                            MessageBox.Show("Nenhum equipamento encontrado com esse código.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao excluir equipamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Captura o nome digitado no TextBox de busca
            string nomeBusca = ConsultarEquipamento.Text.Trim();

            // String de conexão com o banco de dados
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI";

            // Consulta SQL usando a tabela Equipamento
            string query;

            if (string.IsNullOrEmpty(nomeBusca))
            {
                // Se o campo estiver vazio, traz todos os equipamentos
                query = "SELECT * FROM Equipamento";
            }
            else
            {
                // Se tiver nome, filtra por início do nome
                query = "SELECT * FROM Equipamento WHERE nm_Equipamento LIKE @nome";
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
                    MessageBox.Show("Erro ao consultar equipamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ConsultarEquipamento_TextChanged(object sender, EventArgs e)
        {

        }


        private void BtnExcluirEquipamento_Click(object sender, EventArgs e)
        {
            string nomeEquipamento = CaixaDeTextoNomeEquipamento.Text.Trim();

            if (string.IsNullOrWhiteSpace(nomeEquipamento))
            {
                MessageBox.Show("Informe o nome do equipamento que deseja excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CaixaDeTextoNomeEquipamento.Focus();
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                "Tem certeza que deseja excluir este equipamento?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacao != DialogResult.Yes)
                return;

            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI";
            string query = "DELETE FROM Equipamento WHERE nm_Equipamento = @nome";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nome", nomeEquipamento);

                try
                {
                    conn.Open();
                    int linhasAfetadas = cmd.ExecuteNonQuery();

                    if (linhasAfetadas > 0)
                    {
                        MessageBox.Show("Equipamento excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CaixaDeTextoNomeEquipamento.Text = "";
                        mtbEquipamento.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Nenhum equipamento encontrado com esse nome.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao excluir equipamento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


    }

}


