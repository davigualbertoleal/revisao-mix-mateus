using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace revisao.Dados
{
    public static class PedidoRepository
    {
        // Essa classe ajuda a gente a transportar os dados dos itens
        public class ItemVenda
        {
            public int IdProduto { get; set; }
            public decimal Preco { get; set; }
            public int Quantidade { get; set; }
        }

        public static void SalvarPedido(string nomeUsuario, decimal total, List<ItemVenda> itens)
        {
            using (var conn = Db.GetConnection())
            {
                // Inicia uma transação (Tudo ou Nada)
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Descobrir o ID do Usuário pelo nome (Subquery ninja)
                        // E Já insere o pedido na tabela 'pedidos'
                        string sqlPedido = @"
                            INSERT INTO pedidos (usuarioID, dataPedido, valorTotal) 
                            VALUES ((SELECT usuarioID FROM usuarios WHERE nomeUsuario = @nome LIMIT 1), NOW(), @total);
                            SELECT LAST_INSERT_ID();"; // Retorna o ID do pedido que acabou de criar

                        int idPedidoGerado;

                        using (var cmd = new MySqlCommand(sqlPedido, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@nome", nomeUsuario);
                            cmd.Parameters.AddWithValue("@total", total);
                            // Pega o ID do pedido novo
                            idPedidoGerado = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Inserir os Itens (Coxinha, Coca, etc)
                        foreach (var item in itens)
                        {
                            string sqlItem = "INSERT INTO pedidoitens (pedidoID, produtoID, quantidade, valorUnitario) VALUES (@pedID, @prodID, @qtd, @valor)";
                            
                            using (var cmdItem = new MySqlCommand(sqlItem, conn, transaction))
                            {
                                cmdItem.Parameters.AddWithValue("@pedID", idPedidoGerado);
                                cmdItem.Parameters.AddWithValue("@prodID", item.IdProduto);
                                cmdItem.Parameters.AddWithValue("@qtd", 1); // Simplificando: 1 por 1
                                cmdItem.Parameters.AddWithValue("@valor", item.Preco);
                                cmdItem.ExecuteNonQuery();
                            }
                        }

                        // Se chegou aqui, grava tudo de verdade!
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        // Se deu ruim, desfaz tudo
                        transaction.Rollback();
                        throw new Exception("Erro ao gravar venda: " + ex.Message);
                    }
                }
            }
        }
    }
}