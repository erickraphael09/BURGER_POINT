
using Back.BURGER_POINT.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Back.BURGER_POINT.Services
{
    public class PedidoService
    {
        public List<ItemPedido> Itens { get; } = new List<ItemPedido>();

        public void Adicionar(Produto produto, int quantidade)
        {
            if (quantidade <= 0)
                throw new ArgumentException("Quantidade inválida.");

            var item = Itens.FirstOrDefault(
                i => i.id_produto == produto.id_produto
            );

            if (item != null)
                item.quantidade += quantidade;
            else
                Itens.Add(new ItemPedido
                {
                    id_produto = produto.id_produto,
                    Produto = produto,
                    quantidade = quantidade,
                    preco_unitario = produto.preco
                });
        }

        public void AlterarQuantidade(int idProduto, int quantidade)
        {
            if (quantidade <= 0)
                throw new ArgumentException("Quantidade inválida.");

            var item = Itens.FirstOrDefault(
                i => i.id_produto == idProduto
            );

            if (item != null)
                item.quantidade = quantidade;
        }

        public void Remover(int idProduto)
        {
            Itens.RemoveAll(i => i.id_produto == idProduto);
        }

        public decimal CalcularTotal()
        {
            return Itens.Sum(i => i.Subtotal);
        }

        public void Limpar()
        {
            Itens.Clear();
        }
    }
}
