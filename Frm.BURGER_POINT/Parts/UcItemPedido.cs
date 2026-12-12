
using System;
using System.Windows.Forms;
using Back.BURGER_POINT.Models;

namespace Frm.BURGER_POINT.Parts
{
    public partial class CtrItemPedido : UserControl
    {
        private readonly ItemPedido _item;

        public event Action<int, int> QuantidadeAlterada;
        public event Action<int> RemoverClicado;

        public CtrItemPedido(ItemPedido item)
        {
            InitializeComponent();

            _item = item;

            lblNome.Text = item.Produto.nome;
            lblPreco.Text = $"{item.preco_unitario:C} cada";
            lblQuantidade.Text = item.quantidade.ToString();
            lblSubtotal.Text = item.Subtotal.ToString("C");

            btnMais.Click += (s, e) =>
            {
                QuantidadeAlterada?.Invoke(
                    _item.id_produto,
                    _item.quantidade + 1
                );
            };

            btnMenos.Click += (s, e) =>
            {
                if (_item.quantidade > 1)
                {
                    QuantidadeAlterada?.Invoke(
                        _item.id_produto,
                        _item.quantidade - 1
                    );
                }
            };

            btnRemover.Click += (s, e) =>
            {
                RemoverClicado?.Invoke(_item.id_produto);
            };
        }

        private void CtrItemPedido_Load(object sender, EventArgs e)
        {

        }
    }
}
