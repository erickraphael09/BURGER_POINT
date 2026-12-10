using Back.BURGER_POINT.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.BURGER_POINT.Repositories
{
    public class ProdutoRepository
    {
        public List<Produto> Listar()
        {
            var produtos = new List<Produto>();

            string sql = @"SELECT p.id_produto, p.nome, p.descricao, p.preco,
                                  p.imagem, c.nome AS categoria
                           FROM produto p
                           JOIN categoria c ON c.id_categoria = p.id_categoria
                           WHERE p.disponivel = TRUE
                           ORDER BY c.id_categoria, p.nome";

            using (var leitor = Banco.ExecutarConsulta(new MySqlCommand(sql)))
            {
                if (leitor == null) return produtos;

                while (leitor.Read())
                {
                    produtos.Add(new Produto
                    {
                        id_produto = Convert.ToInt32(leitor["id_produto"]),
                        nome = Convert.ToString(leitor["nome"]),
                        descricao = Convert.ToString(leitor["descricao"]),
                        preco = Convert.ToDecimal(leitor["preco"]),
                        categoria = Convert.ToString(leitor["categoria"]),
                        imagem = Convert.ToString(leitor["imagem"])
                    });
                }
            }

            return produtos;
        }
    }
}