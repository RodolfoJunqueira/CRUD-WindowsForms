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
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Sistema_de_Gerenciamento_de_Loja
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        //Estabelecendo conexão com Banco de Dados Sql Server

        SqlConnection con = new SqlConnection(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=db_gestao;Integrated Security=SSPI");

        SqlCommand cm = new SqlCommand();

        SqlDataReader dt;
        private void button1_Click(object sender, EventArgs e)
        {
            if (CaixaDeTextoUsuario.Text == "" || CaixaDeTextoSenha.Text == "")
            {
                MessageBox.Show("Obrigatório preencher os campos Usuário e Senha", "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                con.Open();
                cm.Connection = con;
                cm.CommandText = "SELECT * FROM Administrador WHERE ds_Usuario = @usuario AND ds_Senha = @senha";
                cm.Parameters.Clear(); // Limpa parâmetros anteriores
                cm.Parameters.AddWithValue("@usuario", CaixaDeTextoUsuario.Text);
                cm.Parameters.AddWithValue("@senha", CaixaDeTextoSenha.Text);

                dt = cm.ExecuteReader();

                if (dt.HasRows)
                {
                    Equipamento menu = new Equipamento(); // Substitua por seu formulário principal
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuário ou senha inválidos");
                    CaixaDeTextoUsuario.Clear();
                    CaixaDeTextoSenha.Clear();
                    CaixaDeTextoUsuario.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }


        private void TxtReniciar_Click(object sender, EventArgs e)
        {
            CaixaDeTextoUsuario.Text = "";
            CaixaDeTextoSenha.Text = "";
            CaixaDeTextoUsuario.Focus(); // Coloca o cursor de volta no campo de usuário

        }

        private void Login_Load(object sender, EventArgs e)
        {
            // Faz com que a tecla Enter acione o botão "Entrar"
            this.AcceptButton = BtnEntrar;
        }

        private void CaixaDeTextoSenha_TextChanged(object sender, EventArgs e)
        {
            CaixaDeTextoSenha.UseSystemPasswordChar = true;
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Encerra o programa completamente
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
