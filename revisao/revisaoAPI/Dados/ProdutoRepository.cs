using MySql.Data.MySqlClient;
using System;
using System.Data; // Necessário para usar DataTable

namespace revisao.Dados
{
    public static class ProdutoRepository
    {
        // Método para LISTAR (Já existia)
        public static DataTable ListarProdutos()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Busca só produtos ativos para vender
                    string sql = "SELECT produtoID, nomeProduto, precoProduto FROM produtos WHERE ativo = 1 ORDER BY nomeProduto";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable tabela = new DataTable();
                            tabela.Load(reader);
                            return tabela;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar produtos: " + ex.Message);
            }
        }

        // --- NOVO MÉTODO: ADICIONAR PRODUTO ---
        public static void AdicionarProduto(string nome, decimal preco)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    // Inserimos com ativo = 1 para ele já aparecer na tela de vendas
                    string sql = "INSERT INTO produtos (nomeProduto, precoProduto, ativo) VALUES (@nome, @preco, 1)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", nome);
                        cmd.Parameters.AddWithValue("@preco", preco);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao cadastrar produto no banco: " + ex.Message);
            }
        }
    }
}