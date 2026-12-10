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
            panel1 = new Panel();
            label8 = new Label();
            button6 = new Button();
            label7 = new Label();
            label6 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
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
            // panel1
            // 
            panel1.Controls.Add(label8);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(536, 63);
            panel1.Name = "panel1";
            panel1.Size = new Size(265, 403);
            panel1.TabIndex = 7;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.AppWorkspace;
            label8.Location = new Point(19, 376);
            label8.Name = "label8";
            label8.Size = new Size(236, 13);
            label8.TabIndex = 6;
            label8.Text = "A venda sera apenas simulada nesse escopo.";
            // 
            // button6
            // 
            button6.Location = new Point(24, 339);
            button6.Name = "button6";
            button6.Size = new Size(231, 34);
            button6.TabIndex = 5;
            button6.Text = "Confirmar Pedido";
            button6.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(205, 308);
            label7.Name = "label7";
            label7.Size = new Size(63, 20);
            label7.TabIndex = 4;
            label7.Text = "R$ 0,00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 312);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 3;
            label6.Text = "Total do pedido:";
            // 
            // panel2
            // 
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(14, 47);
            panel2.Name = "panel2";
            panel2.Size = new Size(241, 66);
            panel2.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 32);
            label5.Name = "label5";
            label5.Size = new Size(199, 15);
            label5.TabIndex = 1;
            label5.Text = "Adicione um produto para começar.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 17);
            label4.Name = "label4";
            label4.Size = new Size(158, 15);
            label4.TabIndex = 0;
            label4.Text = "Seu pedido ainda esta vazio. ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(214, 20);
            label3.Name = "label3";
            label3.Size = new Size(41, 13);
            label3.TabIndex = 1;
            label3.Text = "0 Itens";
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
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(-6, 118);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(539, 348);
            flowLayoutPanel1.TabIndex = 8;
            // 
            // FrmPedido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 458);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FrmPedido";
            Text = "FrmPedido";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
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
        private Panel panel1;
        private Label label3;
        private Label label2;
        private Label label7;
        private Label label6;
        private Panel panel2;
        private Label label5;
        private Label label4;
        private Label label8;
        private Button button6;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}