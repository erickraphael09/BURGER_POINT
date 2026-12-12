
using System;
using System.Windows.Forms;
using Frm.BURGER_POINT.Forms;

namespace Frm.BURGER_POINT.Forms
{
    public partial class FrmInicio : Form
    {
        public FrmInicio()
        {
            InitializeComponent();

            btnComerAqui.Click += (s, e) =>
            {
                AbrirPedido("Local");
            };

            btnParaViagem.Click += (s, e) =>
            {
                AbrirPedido("Viagem");
            };
        }

        private void AbrirPedido(string tipo)
        {
            FrmPedido tela = new FrmPedido(tipo);

            tela.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
        }

        private void FrmInicio_Load(object sender, EventArgs e)
        {

        }
    }
}
