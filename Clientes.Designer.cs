namespace Sistema_de_Gerenciamento_de_Loja
{
    partial class Clientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Clientes));
            label14 = new Label();
            label13 = new Label();
            BtnExcluirCliente = new Button();
            BtnAdicionarCliente = new Button();
            BtnEditarCliente = new Button();
            LblCPF = new Label();
            LblNome = new Label();
            CaixaDeTextoNomeCliente = new TextBox();
            panel3 = new Panel();
            label7 = new Label();
            panel1 = new Panel();
            pictureBox7 = new PictureBox();
            pictureBox6 = new PictureBox();
            label6 = new Label();
            pictureBox5 = new PictureBox();
            label5 = new Label();
            pictureBox4 = new PictureBox();
            label4 = new Label();
            pictureBox3 = new PictureBox();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            txtConsultarCliente = new TextBox();
            mtbCPF = new MaskedTextBox();
            button1 = new Button();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label14
            // 
            label14.Font = new Font("Verdana", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.White;
            label14.Location = new Point(1069, 9);
            label14.Name = "label14";
            label14.Size = new Size(60, 27);
            label14.TabIndex = 10;
            label14.Text = "X";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            label14.Click += label14_Click;
            // 
            // label13
            // 
            label13.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(710, 254);
            label13.Name = "label13";
            label13.Size = new Size(213, 25);
            label13.TabIndex = 42;
            label13.Text = "Lista de Clientes";
            label13.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BtnExcluirCliente
            // 
            BtnExcluirCliente.BackColor = Color.Red;
            BtnExcluirCliente.FlatAppearance.BorderSize = 0;
            BtnExcluirCliente.FlatStyle = FlatStyle.Flat;
            BtnExcluirCliente.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnExcluirCliente.ForeColor = Color.White;
            BtnExcluirCliente.Location = new Point(971, 211);
            BtnExcluirCliente.Name = "BtnExcluirCliente";
            BtnExcluirCliente.Size = new Size(316, 40);
            BtnExcluirCliente.TabIndex = 40;
            BtnExcluirCliente.Text = "Excluir";
            BtnExcluirCliente.UseVisualStyleBackColor = false;
            BtnExcluirCliente.Click += BtnExcluirCliente_Click;
            // 
            // BtnAdicionarCliente
            // 
            BtnAdicionarCliente.BackColor = Color.Gold;
            BtnAdicionarCliente.FlatAppearance.BorderSize = 0;
            BtnAdicionarCliente.FlatStyle = FlatStyle.Flat;
            BtnAdicionarCliente.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAdicionarCliente.ForeColor = Color.FromArgb(18, 18, 18);
            BtnAdicionarCliente.Location = new Point(649, 211);
            BtnAdicionarCliente.Name = "BtnAdicionarCliente";
            BtnAdicionarCliente.Size = new Size(316, 40);
            BtnAdicionarCliente.TabIndex = 39;
            BtnAdicionarCliente.Text = "Adicionar ";
            BtnAdicionarCliente.UseVisualStyleBackColor = false;
            BtnAdicionarCliente.Click += BtnAdicionarCliente_Click;
            // 
            // BtnEditarCliente
            // 
            BtnEditarCliente.BackColor = Color.Gold;
            BtnEditarCliente.FlatAppearance.BorderSize = 0;
            BtnEditarCliente.FlatStyle = FlatStyle.Flat;
            BtnEditarCliente.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEditarCliente.ForeColor = Color.FromArgb(18, 18, 18);
            BtnEditarCliente.Location = new Point(327, 211);
            BtnEditarCliente.Name = "BtnEditarCliente";
            BtnEditarCliente.Size = new Size(316, 40);
            BtnEditarCliente.TabIndex = 38;
            BtnEditarCliente.Text = "Editar";
            BtnEditarCliente.UseVisualStyleBackColor = false;
            BtnEditarCliente.Click += BtnEditarCliente_Click;
            // 
            // LblCPF
            // 
            LblCPF.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblCPF.Location = new Point(832, 132);
            LblCPF.Name = "LblCPF";
            LblCPF.Size = new Size(213, 25);
            LblCPF.TabIndex = 30;
            LblCPF.Text = "CPF";
            LblCPF.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LblNome
            // 
            LblNome.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblNome.Location = new Point(613, 132);
            LblNome.Name = "LblNome";
            LblNome.Size = new Size(213, 25);
            LblNome.TabIndex = 29;
            LblNome.Text = "Nome";
            LblNome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // CaixaDeTextoNomeCliente
            // 
            CaixaDeTextoNomeCliente.Location = new Point(613, 160);
            CaixaDeTextoNomeCliente.Name = "CaixaDeTextoNomeCliente";
            CaixaDeTextoNomeCliente.Size = new Size(213, 32);
            CaixaDeTextoNomeCliente.TabIndex = 28;
            CaixaDeTextoNomeCliente.TextChanged += CaixaDeTextoNomeCliente_TextChanged;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Gold;
            panel3.Controls.Add(label14);
            panel3.Controls.Add(label7);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(245, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1141, 59);
            panel3.TabIndex = 27;
            // 
            // label7
            // 
            label7.BackColor = Color.Gold;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.Size = new Size(1141, 59);
            label7.TabIndex = 6;
            label7.Text = "LOCAÇÃO DE MÁQUINAS PESADAS";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gold;
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(245, 648);
            panel1.TabIndex = 26;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(12, 12);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(224, 145);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 16;
            pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(12, 377);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(57, 34);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 9;
            pictureBox6.TabStop = false;
            // 
            // label6
            // 
            label6.BackColor = Color.Gold;
            label6.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(75, 377);
            label6.Name = "label6";
            label6.Size = new Size(97, 34);
            label6.TabIndex = 8;
            label6.Text = "Painel";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(12, 337);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(57, 34);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 15;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // label5
            // 
            label5.BackColor = Color.Gold;
            label5.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(75, 337);
            label5.Name = "label5";
            label5.Size = new Size(131, 34);
            label5.TabIndex = 14;
            label5.Text = "Cobrança";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            label5.Click += label5_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(12, 297);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(57, 34);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 13;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // label4
            // 
            label4.BackColor = Color.Gold;
            label4.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(75, 297);
            label4.Name = "label4";
            label4.Size = new Size(97, 34);
            label4.TabIndex = 12;
            label4.Text = "Cliente";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            label4.Click += label4_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(12, 257);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(57, 34);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 11;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // label2
            // 
            label2.BackColor = Color.Gold;
            label2.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(75, 257);
            label2.Name = "label2";
            label2.Size = new Size(119, 34);
            label2.TabIndex = 10;
            label2.Text = "Categoria";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            label2.Click += label2_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(12, 217);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(57, 34);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gold;
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 590);
            panel2.Name = "panel2";
            panel2.Size = new Size(245, 58);
            panel2.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(45, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(57, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label3
            // 
            label3.BackColor = Color.Gold;
            label3.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(108, 15);
            label3.Name = "label3";
            label3.Size = new Size(56, 34);
            label3.TabIndex = 6;
            label3.Text = "Sair";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Gold;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(75, 217);
            label1.Name = "label1";
            label1.Size = new Size(161, 34);
            label1.TabIndex = 8;
            label1.Text = "Equipamento";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(327, 423);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(960, 216);
            dataGridView1.TabIndex = 44;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtConsultarCliente);
            groupBox1.Location = new Point(327, 286);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(960, 85);
            groupBox1.TabIndex = 45;
            groupBox1.TabStop = false;
            groupBox1.Text = "Consultar por Cliente:";
            // 
            // txtConsultarCliente
            // 
            txtConsultarCliente.Location = new Point(6, 31);
            txtConsultarCliente.Name = "txtConsultarCliente";
            txtConsultarCliente.Size = new Size(463, 32);
            txtConsultarCliente.TabIndex = 46;
            txtConsultarCliente.TextChanged += textBox2_TextChanged;
            // 
            // mtbCPF
            // 
            mtbCPF.Location = new Point(832, 160);
            mtbCPF.Mask = "000.000.000-00";
            mtbCPF.Name = "mtbCPF";
            mtbCPF.Size = new Size(213, 32);
            mtbCPF.TabIndex = 46;
            mtbCPF.MaskInputRejected += mtbCPF_MaskInputRejected;
            // 
            // button1
            // 
            button1.BackColor = Color.Gold;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(327, 377);
            button1.Name = "button1";
            button1.Size = new Size(316, 40);
            button1.TabIndex = 47;
            button1.Text = "Consultar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Clientes
            // 
            AutoScaleDimensions = new SizeF(13F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1386, 648);
            Controls.Add(button1);
            Controls.Add(mtbCPF);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Controls.Add(label13);
            Controls.Add(BtnExcluirCliente);
            Controls.Add(BtnAdicionarCliente);
            Controls.Add(BtnEditarCliente);
            Controls.Add(LblCPF);
            Controls.Add(LblNome);
            Controls.Add(CaixaDeTextoNomeCliente);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(5, 4, 5, 4);
            Name = "Clientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clientes";
            Load += Clientes_Load;
            panel3.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label14;
        private Label label13;
        private Button BtnExcluirCliente;
        private Button BtnAdicionarCliente;
        private Button BtnEditarCliente;
        private Label LblCPF;
        private Label LblNome;
        private TextBox CaixaDeTextoNomeCliente;
        private Panel panel3;
        private Label label7;
        private Panel panel1;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private Label label6;
        private PictureBox pictureBox5;
        private Label label5;
        private PictureBox pictureBox4;
        private Label label4;
        private PictureBox pictureBox3;
        private Label label2;
        private PictureBox pictureBox2;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label1;
        private GroupBox groupBox1;
        private DataGridView dataGridView1;
        private TextBox txtConsultarCliente;
        private MaskedTextBox mtbCPF;
        private Button button1;
    }
}