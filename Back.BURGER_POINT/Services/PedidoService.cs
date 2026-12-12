using Back.BURGER_POINT.Models;
using Back.BURGER_POINT.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Back.BURGER_POINT.Services
{
    public class PedidoService
    {
        public List<ItemPedido> Itens { get; } = new List<ItemPedido>();

        private readonly PedidoRepository _repositorio = new PedidoRepository();
        private bool _finalizando;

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

        public int Finalizar(string formaPagamento)
        {
            if (Itens.Count == 0)
                throw new InvalidOperationException("O pedido está vazio.");

            if (_finalizando)
                throw new InvalidOperationException("O pedido já está sendo finalizado.");

            _finalizando = true;
            try
            {
                var pedido = new Pedido
                {
                    forma_pagamento = formaPagamento,
                    itens = new List<ItemPedido>(Itens)
                };

                int id = _repositorio.Registrar(pedido);
                Limpar();
                return id;
            }
            finally
            {
                _finalizando = false;
            }
        }
    }
}