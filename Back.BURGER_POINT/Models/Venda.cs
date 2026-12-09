using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.BURGER_POINT.Models
{
    public class Pedido
    {
        private int Id_pedido;

        private int Id_cliente;

        private int Id_funcionario;

        private int Data_pedido;

        private int Status;
        private int Forma_pagamento;


        public int id_pedido { get; set; }
        public int? id_cliente { get; set; }
        public int? id_funcionario { get; set; }
        public DateTime data_pedido { get; set; } = DateTime.Now;
        public string status { get; set; } = "Pendente";
        public string forma_pagamento { get; set; }

        public List<ItemPedido> itens { get; set; } = new List<ItemPedido>();

        public decimal Total
        {
            get { return itens.Sum(i => i.Subtotal); }
        }
    }
}