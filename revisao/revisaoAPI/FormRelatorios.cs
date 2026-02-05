using System;
using System.Drawing;
using System.Windows.Forms;
using revisao.Dados;

namespace revisao
{
    public class FormRelatorios : Form
    {
        private DataGridView gridProdutos;
        private DataGridView gridOperadores;

        Color corVermelho = Color.FromArgb(229, 27, 35);
        Color corAzul = Color.FromArgb(0, 51, 153);

        public FormRelatorios()
        {
            this.Text = "Relatórios Gerenciais - Mix Mateus";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            MontarLayout();
            CarregarDados();
        }

        private void MontarLayout()
        {
            // Cabeçalho
            Panel header = new Panel() { Dock = DockStyle.Top, Height = 70, BackColor = corVermelho };
            this.Controls.Add(header);

            Label lblTitulo = new Label() { Text = "PAINEL ADMINISTRATIVO", ForeColor = Color.White, Font = new Font("Arial", 20, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            header.Controls.Add(lblTitulo);

            // Título 1
            Label lblProd = new Label() { Text = "📈 Ranking de Produtos", ForeColor = corAzul, Font = new Font("Arial", 12, FontStyle.Bold), Location = new Point(20, 90), AutoSize = true };
            this.Controls.Add(lblProd);

            // Grid 1 (Produtos)
            gridProdutos = new DataGridView();
            gridProdutos.Location = new Point(20, 120);
            gridProdutos.Size = new Size(840, 200);
            gridProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridProdutos.BackgroundColor = Color.WhiteSmoke;
            gridProdutos.ReadOnly = true; // Só leitura
            this.Controls.Add(gridProdutos);

            // Título 2
            Label lblOp = new Label() { Text = "👤 Desempenho dos Caixas", ForeColor = corAzul, Font = new Font("Arial", 12, FontStyle.Bold), Location = new Point(20, 340), AutoSize = true };
            this.Controls.Add(lblOp);

            // Grid 2 (Operadores)
            gridOperadores = new DataGridView();
            gridOperadores.Location = new Point(20, 370);
            gridOperadores.Size = new Size(840, 150);
            gridOperadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridOperadores.BackgroundColor = Color.WhiteSmoke;
            gridOperadores.ReadOnly = true;
            this.Controls.Add(gridOperadores);
        }

        private void CarregarDados()
        {
            try
            {
                // Puxa do Repository e joga na tela
                gridProdutos.DataSource = RelatorioRepository.GetVendasPorProduto();
                gridOperadores.DataSource = RelatorioRepository.GetVendasPorOperador();
                
                // Formata Dinheiro
                gridProdutos.DataBindingComplete += (s, e) => {
                    gridProdutos.Columns["Faturamento Total"].DefaultCellStyle.Format = "C2";
                };
                gridOperadores.DataBindingComplete += (s, e) => {
                    gridOperadores.Columns["Total Arrecadado"].DefaultCellStyle.Format = "C2";
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar relatórios: " + ex.Message);
            }
        }
    }
}