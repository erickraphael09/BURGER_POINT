using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Back.BURGER_POINT.Models;

namespace Frm.BURGER_POINT.Parts
{

    public partial class CrtProdutoCard : UserControl
    {
        private void CrtProdutoCard_Load(object sender, EventArgs e)
        {

        }

        private readonly Produto _produto;

        public event Action<Produto, int>? AdicionarClicado;

        public CrtProdutoCard(Produto produto)
        {
            InitializeComponent();
            _produto = produto;

            label1.Text = produto.nome;
            label2.Text = produto.descricao;
            label3.Text = produto.preco.ToString("C");

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            string pasta = Path.Combine(Application.StartupPath, "img");
            if (Directory.Exists(pasta) && !string.IsNullOrEmpty(produto.imagem))
            {
                string? arquivo = Directory.GetFiles(pasta, produto.imagem + ".*").FirstOrDefault();
                if (arquivo != null)
                    try { pictureBox1.Image = Image.FromFile(arquivo); }
                    catch { }

                button1.Click += (s, e) =>
            {
                AdicionarClicado?.Invoke(_produto, (int)numericUpDown1.Value);
                numericUpDown1.Value = 1;
            };
            }
        }
    }
}