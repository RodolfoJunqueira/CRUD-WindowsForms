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
    public partial class Categorias : Form
    {
        public Categorias()
        {
            InitializeComponent();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Equipamento telaItens = new Equipamento();
            telaItens.Show();
            this.Hide(); // ou this.Close() se quiser encerrar o menu atual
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

        private void label2_Click(object sender, EventArgs e)
        {
            Categorias telaCategoria = new Categorias();
            telaCategoria.Show();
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

        private void label4_Click(object sender, EventArgs e)
        {
            Clientes telaCliente = new Clientes();
            telaCliente.Show();
            this.Hide();
        }

        private void Categorias_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Clientes telaCliente = new Clientes();
            telaCliente.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Encerra o programa completamente
        }
    }
}
