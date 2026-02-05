using System;
using System.Drawing;
using System.Windows.Forms;
using revisao.Dados;

namespace revisao
{
    public class FormCadastroProduto : Form
    {
        private TextBox txtNomeProd;
        private TextBox txtPrecoProd;

        Color corVermelho = Color.FromArgb(229, 27, 35);
        Color corAzul = Color.FromArgb(0, 51, 153);

        public FormCadastroProduto()
        {
            this.Text = "Novo Produto - Mix Mateus";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            MontarLayout();
        }

        private void MontarLayout()
        {
            // Cabeçalho
            Panel header = new Panel() { Dock = DockStyle.Top, Height = 60, BackColor = corVermelho };
            this.Controls.Add(header);
            Label lblTitulo = new Label() { Text = "NOVO ITEM", ForeColor = Color.White, Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };
            header.Controls.Add(lblTitulo);

            // Campos
            Label lblNome = new Label() { Text = "Nome do Produto:", Location = new Point(30, 90), AutoSize = true, Font = new Font("Arial", 10) };
            this.Controls.Add(lblNome);

            txtNomeProd = new TextBox() { Location = new Point(30, 115), Width = 360, Font = new Font("Arial", 12) };
            this.Controls.Add(txtNomeProd);

            Label lblPreco = new Label() { Text = "Preço Unitário (R$):", Location = new Point(30, 170), AutoSize = true, Font = new Font("Arial", 10) };
            this.Controls.Add(lblPreco);

            txtPrecoProd = new TextBox() { Location = new Point(30, 195), Width = 150, Font = new Font("Arial", 12) };
            this.Controls.Add(txtPrecoProd);

            Label lblDica = new Label() { Text = "*Use vírgula (Ex: 10,50)", Location = new Point(190, 198), ForeColor = Color.Gray, Font = new Font("Arial", 8) };
            this.Controls.Add(lblDica);

            // Botão Salvar
            Button btnSalvar = new Button() { Text = "SALVAR PRODUTO", Location = new Point(30, 280), Width = 360, Height = 50, BackColor = corAzul, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 12, FontStyle.Bold) };
            btnSalvar.Click += BtnSalvar_Click;
            this.Controls.Add(btnSalvar);
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNomeProd.Text) || string.IsNullOrWhiteSpace(txtPrecoProd.Text)) {
                    MessageBox.Show("Preencha tudo!"); return;
                }

                string nome = txtNomeProd.Text;
                decimal preco = Convert.ToDecimal(txtPrecoProd.Text);

                ProdutoRepository.AdicionarProduto(nome, preco);

                MessageBox.Show("✅ Produto cadastrado! Reinicie o programa para aparecer o novo produto.");
                txtNomeProd.Clear(); txtPrecoProd.Clear(); txtNomeProd.Focus();
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }
    }
}