using Back.BURGER_POINT.Models;
using Back.BURGER_POINT.Repositories;
using Back.BURGER_POINT.Services;
using Frm.BURGER_POINT.Parts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Frm.BURGER_POINT.Forms
{
    public partial class FrmPedido : Form
    {
        private readonly PedidoService _pedido = new PedidoService();

        private readonly string _tipoPedido;

        private List<Produto> _produtos = new List<Produto>();

        public FrmPedido() : this("Local")
        {
        }

        public FrmPedido(string tipo)
        {
            InitializeComponent();

            _tipoPedido = tipo;

            button1.Click += (s, e) => MostrarProdutos(null);
            button2.Click += (s, e) => MostrarProdutos("Hambúrgueres");
            button3.Click += (s, e) => MostrarProdutos("Acompanhamentos");
            button4.Click += (s, e) => MostrarProdutos("Bebidas");
            button5.Click += (s, e) => MostrarProdutos("Sobremesas");

            btnConfirmar.Click += (s, e) => ConfirmarPedido();

            Load += (s, e) =>
            {
                CarregarProdutos();
                AtualizarCarrinho();
            };
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void FrmPedido_Load(object sender, EventArgs e)
        {
        }

        private void CarregarProdutos()
        {
            _produtos = new ProdutoRepository().Listar();
            MostrarProdutos(null);
        }

        private void MostrarProdutos(string categoria)
        {
            flpProdutos.Controls.Clear();

            foreach (var produto in _produtos.Where(p =>
                categoria == null || p.categoria == categoria))
            {
                var card = new CrtProdutoCard(produto);

                card.AdicionarClicado += (p, qtd) =>
                {
                    _pedido.Adicionar(p, qtd);
                    AtualizarCarrinho();
                };

                flpProdutos.Controls.Add(card);
            }
        }

        private void AtualizarCarrinho()
        {
            flpCarrinho.Controls.Clear();

            bool vazio = _pedido.Itens.Count == 0;

            pnlCarrinho.Visible = vazio;
            flpCarrinho.Visible = !vazio;

            lblVazio1.Visible = vazio;
            lblVazio2.Visible = vazio;

            foreach (var item in _pedido.Itens)
            {
                var controle = new CtrItemPedido(item);

                controle.Size = new System.Drawing.Size(260, 70);

                controle.QuantidadeAlterada += (id, qtd) =>
                {
                    _pedido.AlterarQuantidade(id, qtd);
                    AtualizarCarrinho();
                };

                controle.RemoverClicado += id =>
                {
                    _pedido.Remover(id);
                    AtualizarCarrinho();
                };

                flpCarrinho.Controls.Add(controle);
            }

            int quantidade = _pedido.Itens.Sum(i => i.quantidade);

            lblQtdItens.Text = $"{quantidade} Itens";
            lblTotal.Text = _pedido.CalcularTotal().ToString("C");
        }

        private void ConfirmarPedido()
        {
            if (_pedido.Itens.Count == 0)
            {
                MessageBox.Show(
                    "Adicione produtos antes de confirmar o pedido.",
                    "Carrinho vazio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult resultado = MessageBox.Show(
                "Deseja confirmar este pedido?",
                "Confirmar Pedido",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    int numero = _pedido.Finalizar("Balcão");
                    AtualizarCarrinho();

                    MessageBox.Show(
                        $"Pedido confirmado!\nSua senha: {numero:D4}\nRetire no balcão.",
                        "Burger Point",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Não foi possível gravar o pedido: " + ex.Message,
                        "Erro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void pnl_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}