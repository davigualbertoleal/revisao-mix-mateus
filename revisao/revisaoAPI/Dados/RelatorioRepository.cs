using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace revisao.Dados
{
    public static class RelatorioRepository
    {
        // RELATÓRIO 1: Vendas por Produto (O que mais sai?)
        // Usa: INNER JOIN (juntar itens com nomes), SUM (somar qtd e valor), GROUP BY (agrupar por produto)
        public static DataTable GetVendasPorProduto()
        {
            using (var conn = Db.GetConnection())
            {
                string sql = @"
                    SELECT 
                        p.nomeProduto AS 'Produto', 
                        SUM(pi.quantidade) AS 'Qtd Vendida', 
                        SUM(pi.quantidade * pi.valorUnitario) AS 'Faturamento Total'
                    FROM pedidoitens pi
                    INNER JOIN produtos p ON pi.produtoID = p.produtoID
                    GROUP BY p.nomeProduto
                    ORDER BY 'Faturamento Total' DESC";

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

        // RELATÓRIO 2: Vendas por Operador (Quem trabalhou mais?)
        // Usa: INNER JOIN (pedidos com usuários), COUNT (contar notas), SUM (somar total)
        public static DataTable GetVendasPorOperador()
        {
            using (var conn = Db.GetConnection())
            {
                string sql = @"
                    SELECT 
                        u.nomeUsuario AS 'Operador', 
                        COUNT(p.pedidoID) AS 'Qtd Vendas', 
                        SUM(p.valorTotal) AS 'Total Arrecadado'
                    FROM pedidos p
                    INNER JOIN usuarios u ON p.usuarioID = u.usuarioID
                    GROUP BY u.nomeUsuario";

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
    }
}