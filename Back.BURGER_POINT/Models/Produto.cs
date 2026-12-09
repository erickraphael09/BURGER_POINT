using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.BURGER_POINT.Models
{
    public class Produto
    {
        private int Id_produto;

        private string Nome;

        private string Descricao;

        private decimal Preco;

        private int Id_categoria;

        private int Categoria;

        public string Imagem;

        public bool Disponivel;


        public int id_produto { get; set; }
        public string nome { get; set; }
        public string descricao { get; set; }
        public decimal preco { get; set; }
        public int id_categoria { get; set; }
        public string categoria { get; set; }
        public string imagem { get; set; }
        public bool disponivel { get; set; } = true;
    }
}