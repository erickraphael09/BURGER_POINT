namespace Frm.BURGER_POINT.Forms
{
    partial class FrmPedido
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            pnl = new Panel();
            flpCarrinho = new FlowLayoutPanel();
            label8 = new Label();
            btnConfirmar = new Button();
            lblTotal = new Label();
            label6 = new Label();
            pnlCarrinho = new Panel();
            lblVazio2 = new Label();
            lblVazio1 = new Label();
            lblQtdItens = new Label();
            label2 = new Label();
            flpProdutos = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnl.SuspendLayout();
            pnlCarrinho.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.cabecalho_sem_espaco;
            pictureBox1.Location = new Point(-519, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1804, 66);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 66);
            label1.Name = "label1";
            label1.Size = new Size(135, 20);
            label1.TabIndex = 1;
            label1.Text = "Monte seu pedido";
            // 
            // button1
            // 
            button1.Location = new Point(21, 89);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Todos";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(102, 89);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Lanches";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(183, 89);
            button3.Name = "button3";
            button3.Size = new Size(123, 23);
            button3.TabIndex = 4;
            button3.Text = "Acompanhamentos";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(312, 89);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 5;
            button4.Text = "Bebida";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(393, 89);
            button5.Name = "button5";
            button5.Size = new Size(85, 23);
            button5.TabIndex = 6;
            button5.Text = "Sobremesas";
            button5.UseVisualStyleBackColor = true;
            // 
            // pnl
            // 
            pnl.Controls.Add(flpCarrinho);
            pnl.Controls.Add(label8);
            pnl.Controls.Add(btnConfirmar);
            pnl.Controls.Add(lblTotal);
            pnl.Controls.Add(label6);
            pnl.Controls.Add(pnlCarrinho);
            pnl.Controls.Add(lblQtdItens);
            pnl.Controls.Add(label2);
            pnl.Location = new Point(536, 63);
            pnl.Name = "pnl";
            pnl.Size = new Size(326, 479);
            pnl.TabIndex = 7;
            pnl.Paint += pnl_Paint;
            // 
            // flpCarrinho
            // 
            flpCarrinho.AutoScroll = true;
            flpCarrinho.FlowDirection = FlowDirection.TopDown;
            flpCarrinho.Location = new Point(44, 119);
            flpCarrinho.Name = "flpCarrinho";
            flpCarrinho.Size = new Size(300, 260);
            flpCarrinho.TabIndex = 7;
            flpCarrinho.WrapContents = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.AppWorkspace;
            label8.Location = new Point(14, 459);
            label8.Name = "label8";
            label8.Size = new Size(236, 13);
            label8.TabIndex = 6;
            label8.Text = "A venda sera apenas simulada nesse escopo.";
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(14, 423);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(302, 34);
            btnConfirmar.TabIndex = 5;
            btnConfirmar.Text = "Confirmar Pedido";
            btnConfirmar.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(253, 392);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(63, 20);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "R$ 0,00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 396);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 3;
            label6.Text = "Total do pedido:";
            // 
            // pnlCarrinho
            // 
            pnlCarrinho.Controls.Add(lblVazio2);
            pnlCarrinho.Controls.Add(lblVazio1);
            pnlCarrinho.Location = new Point(14, 47);
            pnlCarrinho.Name = "pnlCarrinho";
            pnlCarrinho.Size = new Size(302, 66);
            pnlCarrinho.TabIndex = 2;
            // 
            // lblVazio2
            // 
            lblVazio2.AutoSize = true;
            lblVazio2.Location = new Point(54, 32);
            lblVazio2.Name = "lblVazio2";
            lblVazio2.Size = new Size(199, 15);
            lblVazio2.TabIndex = 1;
            lblVazio2.Text = "Adicione um produto para começar.";
            // 
            // lblVazio1
            // 
            lblVazio1.AutoSize = true;
            lblVazio1.Location = new Point(72, 17);
            lblVazio1.Name = "lblVazio1";
            lblVazio1.Size = new Size(158, 15);
            lblVazio1.TabIndex = 0;
            lblVazio1.Text = "Seu pedido ainda esta vazio. ";
            // 
            // lblQtdItens
            // 
            lblQtdItens.AutoSize = true;
            lblQtdItens.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQtdItens.Location = new Point(275, 20);
            lblQtdItens.Name = "lblQtdItens";
            lblQtdItens.Size = new Size(41, 13);
            lblQtdItens.TabIndex = 1;
            lblQtdItens.Text = "0 Itens";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(14, 15);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 0;
            label2.Text = "Seu Pedido";
            // 
            // flpProdutos
            // 
            flpProdutos.AutoScroll = true;
            flpProdutos.Location = new Point(-6, 118);
            flpProdutos.Name = "flpProdutos";
            flpProdutos.Size = new Size(539, 424);
            flpProdutos.TabIndex = 8;
            flpProdutos.Paint += flowLayoutPanel1_Paint;
            // 
            // FrmPedido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(864, 544);
            Controls.Add(flpProdutos);
            Controls.Add(pnl);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FrmPedido";
            Text = "FrmPedido";
            Load += FrmPedido_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnl.ResumeLayout(false);
            pnl.PerformLayout();
            pnlCarrinho.ResumeLayout(false);
            pnlCarrinho.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Panel pnl;
        private Label lblQtdItens;
        private Label label2;
        private Label lblTotal;
        private Label label6;
        private Panel pnlCarrinho;
        private Label lblVazio2;
        private Label lblVazio1;
        private Label label8;
        private Button btnConfirmar;
        private FlowLayoutPanel flpProdutos;
        private FlowLayoutPanel flpCarrinho;
    }
}