namespace Frm.BURGER_POINT.Forms
{
    partial class FrmInicio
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
            label2 = new Label();
            btnComerAqui = new Button();
            btnParaViagem = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.iconedoidao;
            pictureBox1.Location = new Point(373, 66);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 50);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(302, 142);
            label1.Name = "label1";
            label1.Size = new Size(192, 40);
            label1.TabIndex = 1;
            label1.Text = "Burger Point";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(322, 201);
            label2.Name = "label2";
            label2.Size = new Size(150, 15);
            label2.TabIndex = 2;
            label2.Text = "Toque para iniciar o pedido";
            // 
            // btnComerAqui
            // 
            btnComerAqui.BackColor = Color.FromArgb(244, 179, 66);
            btnComerAqui.Location = new Point(276, 250);
            btnComerAqui.Name = "btnComerAqui";
            btnComerAqui.Size = new Size(102, 49);
            btnComerAqui.TabIndex = 3;
            btnComerAqui.Text = "Comer Aqui";
            btnComerAqui.UseVisualStyleBackColor = false;
            // 
            // btnParaViagem
            // 
            btnParaViagem.ForeColor = Color.FromArgb(244, 179, 66);
            btnParaViagem.Location = new Point(412, 250);
            btnParaViagem.Name = "btnParaViagem";
            btnParaViagem.Size = new Size(122, 49);
            btnParaViagem.TabIndex = 4;
            btnParaViagem.Text = "Para Viagem";
            btnParaViagem.UseVisualStyleBackColor = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.cabecalho_sem_espaco1;
            pictureBox2.Location = new Point(-271, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(1351, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click_1;
            // 
            // FrmInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(21, 28, 46);
            ClientSize = new Size(800, 398);
            Controls.Add(pictureBox2);
            Controls.Add(btnParaViagem);
            Controls.Add(btnComerAqui);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FrmInicio";
            Text = "FrmInicio";
            Load += FrmInicio_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Button btnComerAqui;
        private Button btnParaViagem;
        private PictureBox pictureBox2;
    }
}