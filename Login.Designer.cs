namespace Sistema_de_Gerenciamento_de_Loja
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            groupBox1 = new GroupBox();
            TxtReniciar = new Label();
            BtnEntrar = new Button();
            Senha = new Label();
            CaixaDeTextoSenha = new TextBox();
            Usuario = new Label();
            CaixaDeTextoUsuario = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            label14 = new Label();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(TxtReniciar);
            groupBox1.Controls.Add(BtnEntrar);
            groupBox1.Controls.Add(Senha);
            groupBox1.Controls.Add(CaixaDeTextoSenha);
            groupBox1.Controls.Add(Usuario);
            groupBox1.Controls.Add(CaixaDeTextoUsuario);
            groupBox1.Location = new Point(290, 217);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(724, 286);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Formulário de Login";
            // 
            // TxtReniciar
            // 
            TxtReniciar.Font = new Font("Verdana", 10.8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            TxtReniciar.ForeColor = Color.Crimson;
            TxtReniciar.Location = new Point(328, 245);
            TxtReniciar.Name = "TxtReniciar";
            TxtReniciar.Size = new Size(83, 27);
            TxtReniciar.TabIndex = 14;
            TxtReniciar.Text = "Reniciar";
            TxtReniciar.Click += TxtReniciar_Click;
            // 
            // BtnEntrar
            // 
            BtnEntrar.BackColor = Color.Gold;
            BtnEntrar.FlatAppearance.BorderSize = 0;
            BtnEntrar.FlatStyle = FlatStyle.Flat;
            BtnEntrar.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnEntrar.ForeColor = Color.FromArgb(18, 18, 18);
            BtnEntrar.Location = new Point(208, 182);
            BtnEntrar.Name = "BtnEntrar";
            BtnEntrar.Size = new Size(316, 40);
            BtnEntrar.TabIndex = 13;
            BtnEntrar.Text = "Entrar";
            BtnEntrar.UseVisualStyleBackColor = false;
            BtnEntrar.Click += button1_Click;
            // 
            // Senha
            // 
            Senha.AutoSize = true;
            Senha.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Senha.Location = new Point(208, 101);
            Senha.Name = "Senha";
            Senha.Size = new Size(88, 25);
            Senha.TabIndex = 12;
            Senha.Text = "Senha:";
            // 
            // CaixaDeTextoSenha
            // 
            CaixaDeTextoSenha.Location = new Point(208, 129);
            CaixaDeTextoSenha.Name = "CaixaDeTextoSenha";
            CaixaDeTextoSenha.Size = new Size(316, 27);
            CaixaDeTextoSenha.TabIndex = 11;
            CaixaDeTextoSenha.TextChanged += CaixaDeTextoSenha_TextChanged;
            // 
            // Usuario
            // 
            Usuario.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Usuario.Location = new Point(208, 38);
            Usuario.Name = "Usuario";
            Usuario.Size = new Size(213, 25);
            Usuario.TabIndex = 10;
            Usuario.Text = "Usuário:";
            // 
            // CaixaDeTextoUsuario
            // 
            CaixaDeTextoUsuario.Location = new Point(208, 66);
            CaixaDeTextoUsuario.MaxLength = 20;
            CaixaDeTextoUsuario.Name = "CaixaDeTextoUsuario";
            CaixaDeTextoUsuario.Size = new Size(316, 27);
            CaixaDeTextoUsuario.TabIndex = 9;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gold;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label4);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(284, 515);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 10.2F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(116, 486);
            label1.Name = "label1";
            label1.Size = new Size(163, 20);
            label1.TabIndex = 4;
            label1.Text = "Rodolfo Junqueira";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 10.2F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(114, 463);
            label4.Name = "label4";
            label4.Size = new Size(165, 20);
            label4.TabIndex = 3;
            label4.Text = "Desenvolvido por:";
            label4.Click += label4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(290, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(724, 202);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // label14
            // 
            label14.Font = new Font("Verdana", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Black;
            label14.Location = new Point(954, 9);
            label14.Name = "label14";
            label14.Size = new Size(60, 27);
            label14.TabIndex = 11;
            label14.Text = "X";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            label14.Click += label14_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1026, 515);
            Controls.Add(label14);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Panel panel1;
        private Label TxtReniciar;
        private Button BtnEntrar;
        private Label Senha;
        private TextBox CaixaDeTextoSenha;
        private Label Usuario;
        private TextBox CaixaDeTextoUsuario;
        private PictureBox pictureBox1;
        private Label label14;
        private Label label1;
        private Label label4;
    }
}