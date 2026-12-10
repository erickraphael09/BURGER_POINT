using Back.BURGER_POINT.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.BURGER_POINT.Repositories
{
    public class PedidoRepository
    {
        public int Registrar(Pedido pedido)
        {
            if (pedido.itens.Count == 0)
                throw new InvalidOperationException("Pedido vazio.");

            using (var conexao = Banco.ObterConexao())
            {
                conexao.Open();

                using (var transacao = conexao.BeginTransaction())
                {
                    try
                    {
                        var cmdPedido = new MySqlCommand(
                            @"INSERT INTO pedido (id_cliente, id_funcionario, data_pedido, status, total)
                              VALUES (NULL, NULL, @data, @status, 0)", conexao, transacao);
                        cmdPedido.Parameters.AddWithValue("@data", pedido.data_pedido);
                        cmdPedido.Parameters.AddWithValue("@status", pedido.status);
                        cmdPedido.ExecuteNonQuery();

                        int idPedido = (int)cmdPedido.LastInsertedId;

                        foreach (var item in pedido.itens)
                        {
                            var cmdItem = new MySqlCommand(
                                @"INSERT INTO item_pedido (id_pedido, id_produto, quantidade, preco_unitario)
                                  SELECT @pedido, id_produto, @qtd, preco
                                  FROM produto
                                  WHERE id_produto = @produto AND disponivel = TRUE",
                                conexao, transacao);
                            cmdItem.Parameters.AddWithValue("@pedido", idPedido);
                            cmdItem.Parameters.AddWithValue("@produto", item.id_produto);
                            cmdItem.Parameters.AddWithValue("@qtd", item.quantidade);

                            if (cmdItem.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("Produto indisponível: " + item.id_produto);
                        }

                        var cmdTotal = new MySqlCommand(
                            @"UPDATE pedido
                              SET total = (SELECT SUM(quantidade * preco_unitario)
                                           FROM item_pedido WHERE id_pedido = @id)
                              WHERE id_pedido = @id", conexao, transacao);
                        cmdTotal.Parameters.AddWithValue("@id", idPedido);
                        cmdTotal.ExecuteNonQuery();

                        var cmdPag = new MySqlCommand(
                            @"INSERT INTO pagamento (id_pedido, forma, valor)
                              SELECT id_pedido, @forma, total FROM pedido WHERE id_pedido = @id",
                            conexao, transacao);
                        cmdPag.Parameters.AddWithValue("@forma", pedido.forma_pagamento);
                        cmdPag.Parameters.AddWithValue("@id", idPedido);
                        cmdPag.ExecuteNonQuery();

                        transacao.Commit();
                        return idPedido;
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}