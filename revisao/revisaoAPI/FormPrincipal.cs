using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Collections.Generic;
using revisao.Dados;

namespace revisao
{
    public class FormPrincipal : Form
    {
        private FlowLayoutPanel painelProdutos;
        private ListBox listaPedido;
        private Label lblTotal;
        private Button btnFinalizar;
        
        private decimal valorTotal = 0;
        private string nomeAtendente; 
        private List<PedidoRepository.ItemVenda> carrinho = new List<PedidoRepository.ItemVenda>();

        Color corVermelho = Color.FromArgb(229, 27, 35);
        Color corAzul = Color.FromArgb(0, 51, 153);
        Color corCupom = Color.FromArgb(255, 255, 230);

        public FormPrincipal(string usuario)
        {
            this.nomeAtendente = usuario.Trim();
            ConfigurarJanela();
            MontarLayoutMateus();
            CarregarProdutosDoBanco();
        }

        private void ConfigurarJanela()
        {
            this.Text = "PDV Mix Mateus";
            this.Size = new Size(900, 750); 
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
        }

        private void MontarLayoutMateus()
        {
            // Topo
            Panel header = new Panel() { Dock = DockStyle.Top, Height = 80, BackColor = corVermelho };
            this.Controls.Add(header);
            
            Label lblLogo = new Label() { Text = "MIX MATEUS", ForeColor = Color.White, Font = new Font("Arial Black", 24, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            header.Controls.Add(lblLogo);
            
            Label lblUsuario = new Label() { Text = $"Operador: {nomeAtendente}", ForeColor = Color.White, Font = new Font("Arial", 12), Location = new Point(600, 30), AutoSize = true };
            header.Controls.Add(lblUsuario);

            // Painel Produtos
            painelProdutos = new FlowLayoutPanel() { Location = new Point(20, 120), Size = new Size(500, 550), AutoScroll = true };
            this.Controls.Add(painelProdutos);

            // Cupom - Aumentei para caber 2 botões
            Panel panelCupom = new Panel() { Location = new Point(540, 120), Size = new Size(320, 580), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(panelCupom);

            Label lblCupomTitulo = new Label() { Text = "CUPOM FISCAL", Location = new Point(0, 0), Size = new Size(320, 40), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.LightGray, Font = new Font("Courier New", 12, FontStyle.Bold) };
            panelCupom.Controls.Add(lblCupomTitulo);

            listaPedido = new ListBox() { Location = new Point(10, 50), Size = new Size(300, 280), BorderStyle = BorderStyle.None, BackColor = corCupom, Font = new Font("Courier New", 10) };
            panelCupom.Controls.Add(listaPedido);

            lblTotal = new Label() { Text = "R$ 0,00", Location = new Point(10, 340), Size = new Size(300, 40), TextAlign = ContentAlignment.MiddleRight, Font = new Font("Arial", 22, FontStyle.Bold), ForeColor = corVermelho };
            panelCupom.Controls.Add(lblTotal);

            // Botão Finalizar
            btnFinalizar = new Button() { Text = "F5 - FINALIZAR VENDA", Location = new Point(10, 400), Size = new Size(300, 50), BackColor = corAzul, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Arial", 12, FontStyle.Bold) };
            btnFinalizar.Click += BtnFinalizar_Click;
            panelCupom.Controls.Add(btnFinalizar);

            // --- BOTÃO 1: RELATÓRIOS ---
            Button btnRelatorios = new Button() { 
                Text = "RELATÓRIOS", 
                Location = new Point(10, 470), 
                Size = new Size(145, 40), 
                BackColor = Color.DimGray, 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnRelatorios.Click += (s, e) => new FormRelatorios().ShowDialog();
            panelCupom.Controls.Add(btnRelatorios);

            // --- BOTÃO 2: CADASTRAR PRODUTO ---
            Button btnCadastro = new Button() { 
                Text = "NOVO PRODUTO", 
                Location = new Point(165, 470), 
                Size = new Size(145, 40), 
                BackColor = Color.DarkGreen, 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnCadastro.Click += (s, e) => new FormCadastroProduto().ShowDialog();
            panelCupom.Controls.Add(btnCadastro);

            // --- SEGURANÇA ---
            string usuarioAtual = this.nomeAtendente.ToLower();
            bool isAdmin = (usuarioAtual == "admin" || usuarioAtual == "administrador");

            btnRelatorios.Visible = isAdmin;
            btnCadastro.Visible = isAdmin;
        }

        private void CarregarProdutosDoBanco()
        {
            try
            {
                painelProdutos.Controls.Clear(); // Limpa antes de carregar pra não duplicar
                DataTable produtos = ProdutoRepository.ListarProdutos();
                foreach (DataRow linha in produtos.Rows)
                {
                    string nome = linha["nomeProduto"].ToString();
                    decimal preco = Convert.ToDecimal(linha["precoProduto"]);
                    int id = Convert.ToInt32(linha["produtoID"]);

                    Button btn = new Button() { Size = new Size(150, 100), BackColor = Color.White, FlatStyle = FlatStyle.Flat, Text = $"{nome}\n\nR$ {preco:N2}", Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = corAzul };
                    btn.Tag = new { Id = id, Preco = preco, Nome = nome };
                    btn.Click += (sender, e) => AdicionarItem(sender);
                    painelProdutos.Controls.Add(btn);
                }
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }

        private void AdicionarItem(object sender)
        {
            Button btnClicado = (Button)sender;
            dynamic produto = btnClicado.Tag;

            listaPedido.Items.Add($"{produto.Nome.PadRight(15).Substring(0,10)}... R$ {produto.Preco:N2}");
            valorTotal += (decimal)produto.Preco;
            lblTotal.Text = $"R$ {valorTotal:N2}";

            carrinho.Add(new PedidoRepository.ItemVenda { IdProduto = produto.Id, Preco = (decimal)produto.Preco, Quantidade = 1 });
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            if (carrinho.Count == 0) { MessageBox.Show("Caixa Livre."); return; }
            try
            {
                PedidoRepository.SalvarPedido(nomeAtendente, valorTotal, carrinho);
                MessageBox.Show("✅ VENDA REGISTRADA!");
                listaPedido.Items.Clear(); carrinho.Clear(); valorTotal = 0; lblTotal.Text = "R$ 0,00";
            }
            catch (Exception ex) { MessageBox.Show("❌ ERRO: " + ex.Message); }
        }
    }
}