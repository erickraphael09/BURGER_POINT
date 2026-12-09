using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.BURGER_POINT.Models
{
    public class ItemPedido
    {
        private int Id_item;

        private int Id_pedido;

        private int Id_produto;

        private int Quantidade;

        private decimal Preco_Unitario;


        public int id_item {  get; set; }

        public int id_pedido { get; set;  }

        public int id_produto {  get; set; }
        
        public int quantidade {  get; set; }

        public decimal preco_unitario {  get; set; }

        public Produto Produto { get; set; }
        
        public decimal Subtotal
        {
            get { return Quantidade * preco_unitario; }
        }
    }
}
