
namespace Back.BURGER_POINT.Models
{
    public class ItemPedido
    {
        public int id_item { get; set; }

        public int id_pedido { get; set; }

        public int id_produto { get; set; }

        public int quantidade { get; set; }

        public decimal preco_unitario { get; set; }

        public Produto Produto { get; set; }

        public decimal Subtotal
        {
            get { return quantidade * preco_unitario; }
        }
    }
}
