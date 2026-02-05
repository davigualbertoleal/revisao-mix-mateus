using System;
using System.Drawing;
using System.Windows.Forms;
using revisao.Dados;

namespace revisao
{
    public partial class Form1 : Form
    {
        private TextBox txtLogin;
        private TextBox txtSenha;
        private Button btnEntrar;
        private Label lblStatus;

        // Cores do Mix Mateus
        Color corVermelho = Color.FromArgb(229, 27, 35); // Vermelho Mateus
        Color corBranca = Color.White;

        public Form1()
        {
            InitializeComponent();
            MontarTelaMateus();
        }

        private void MontarTelaMateus()
        {
            this.Text = "Mix Mateus - Login PDV";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = corVermelho; // Fundo Vermelho
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Título / Logo
            Label lblTitulo = new Label();
            lblTitulo.Text = "MIX MATEUS";
            lblTitulo.Font = new Font("Arial Black", 24, FontStyle.Bold);
            lblTitulo.ForeColor = corBranca;
            lblTitulo.Location = new Point(0, 20);
            lblTitulo.Size = new Size(400, 50);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitulo);

            Label lblSub = new Label() { Text = "SISTEMA DE VENDAS", ForeColor = Color.Yellow, Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(0, 60), Size = new Size(400, 20), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblSub);

            // Painel Branco centralizado
            Panel panelLogin = new Panel();
            panelLogin.Size = new Size(300, 200);
            panelLogin.Location = new Point(45, 90);
            panelLogin.BackColor = corBranca;
            this.Controls.Add(panelLogin);

            // Inputs dentro do painel branco
            Label lbl1 = new Label() { Text = "Usuário:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Arial", 10) };
            panelLogin.Controls.Add(lbl1);

            txtLogin = new TextBox() { Location = new Point(20, 45), Width = 260, Font = new Font("Arial", 12) };
            panelLogin.Controls.Add(txtLogin);

            Label lbl2 = new Label() { Text = "Senha:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Arial", 10) };
            panelLogin.Controls.Add(lbl2);

            txtSenha = new TextBox() { Location = new Point(20, 105), Width = 260, PasswordChar = '*', Font = new Font("Arial", 12) };
            panelLogin.Controls.Add(txtSenha);

            btnEntrar = new Button() { Text = "ACESSAR PDV", Location = new Point(20, 145), Width = 260, Height = 40, BackColor = Color.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEntrar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnEntrar.Click += BtnEntrar_Click;
            panelLogin.Controls.Add(btnEntrar);

            lblStatus = new Label() { Text = "", Location = new Point(0, 300), Size = new Size(400, 20), TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White };
            this.Controls.Add(lblStatus);
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string senha = txtSenha.Text;

            try
            {
                string nomeUsuario = UsuarioRepository.Logar(login, senha);

                if (nomeUsuario != null)
                {
                    this.Hide();
                    FormPrincipal telaPrincipal = new FormPrincipal(nomeUsuario);
                    telaPrincipal.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuário não encontrado!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}