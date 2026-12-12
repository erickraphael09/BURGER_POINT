namespace Frm.BURGER_POINT.Parts
{
    partial class CtrItemPedido
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            lblNome = new Label();
            lblPreco = new Label();
            lblQuantidade = new Label();
            btnMais = new Button();
            btnMenos = new Button();
            lblSubtotal = new Label();
            btnRemover = new Button();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.Location = new Point(3, 6);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(77, 21);
            lblNome.TabIndex = 0;
            lblNome.Text = "X-Burger";
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Location = new Point(3, 28);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(78, 15);
            lblPreco.TabIndex = 1;
            lblPreco.Text = "R$ 18,00 cada";
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuantidade.Location = new Point(36, 44);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(19, 21);
            lblQuantidade.TabIndex = 2;
            lblQuantidade.Text = "2";
            // 
            // btnMais
            // 
            btnMais.BackColor = Color.FromArgb(244, 179, 66);
            btnMais.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMais.Location = new Point(60, 42);
            btnMais.Name = "btnMais";
            btnMais.Size = new Size(28, 24);
            btnMais.TabIndex = 3;
            btnMais.Text = "+";
            btnMais.UseVisualStyleBackColor = false;
            // 
            // btnMenos
            // 
            btnMenos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenos.Location = new Point(3, 42);
            btnMenos.Name = "btnMenos";
            btnMenos.Size = new Size(28, 24);
            btnMenos.TabIndex = 4;
            btnMenos.Text = "-";
            btnMenos.UseVisualStyleBackColor = true;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(140, 44);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(65, 20);
            lblSubtotal.TabIndex = 5;
            lblSubtotal.Text = "R$ 36,00";
            // 
            // btnRemover
            // 
            btnRemover.BackColor = Color.Brown;
            btnRemover.Location = new Point(225, 6);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(28, 24);
            btnRemover.TabIndex = 6;
            btnRemover.Text = "X";
            btnRemover.UseVisualStyleBackColor = false;
            // 
            // CtrItemPedido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnRemover);
            Controls.Add(lblSubtotal);
            Controls.Add(btnMenos);
            Controls.Add(btnMais);
            Controls.Add(lblQuantidade);
            Controls.Add(lblPreco);
            Controls.Add(lblNome);
            Name = "CtrItemPedido";
            Size = new Size(338, 92);
            Load += CtrItemPedido_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lblPreco;
        private Label lblQuantidade;
        private Button btnMais;
        private Button btnMenos;
        private Label lblSubtotal;
        private Button btnRemover;
    }
}
