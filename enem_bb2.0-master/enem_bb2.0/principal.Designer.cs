namespace enem_bb2._0
{
    partial class principal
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            excluir = new Button();
            atualizar = new Button();
            listar = new Button();
            listView1 = new ListView();
            textBox001 = new TextBox();
            textBox002 = new TextBox();
            textBox3 = new TextBox();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(310, 76);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 0;
            label1.Text = "Bem Vindo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(351, 170);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(351, 242);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(351, 314);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(540, 170);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(540, 242);
            label6.Name = "label6";
            label6.Size = new Size(0, 15);
            label6.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(540, 314);
            label7.Name = "label7";
            label7.Size = new Size(0, 15);
            label7.TabIndex = 6;
            // 
            // excluir
            // 
            excluir.Location = new Point(432, 170);
            excluir.Name = "excluir";
            excluir.Size = new Size(75, 23);
            excluir.TabIndex = 7;
            excluir.Text = "excluir";
            excluir.UseVisualStyleBackColor = true;
            excluir.Click += excluir_Click;
            // 
            // atualizar
            // 
            atualizar.Location = new Point(432, 238);
            atualizar.Name = "atualizar";
            atualizar.Size = new Size(75, 23);
            atualizar.TabIndex = 8;
            atualizar.Text = "atualizar";
            atualizar.UseVisualStyleBackColor = true;
            atualizar.Click += atualizar_Click;
            // 
            // listar
            // 
            listar.Location = new Point(631, 306);
            listar.Name = "listar";
            listar.Size = new Size(75, 23);
            listar.TabIndex = 10;
            listar.Text = "listar";
            listar.UseVisualStyleBackColor = true;
            listar.Click += listar_Click;
            // 
            // listView1
            // 
            listView1.Location = new Point(611, 109);
            listView1.Name = "listView1";
            listView1.Size = new Size(121, 180);
            listView1.TabIndex = 11;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // textBox001
            // 
            textBox001.Location = new Point(301, 171);
            textBox001.Name = "textBox001";
            textBox001.Size = new Size(100, 23);
            textBox001.TabIndex = 12;
            // 
            // textBox002
            // 
            textBox002.Location = new Point(169, 234);
            textBox002.Name = "textBox002";
            textBox002.Size = new Size(100, 23);
            textBox002.TabIndex = 13;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(301, 234);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(169, 216);
            label8.Name = "label8";
            label8.Size = new Size(101, 15);
            label8.TabIndex = 17;
            label8.Text = "id a ser atualizado";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(319, 216);
            label9.Name = "label9";
            label9.Size = new Size(36, 15);
            label9.TabIndex = 18;
            label9.Text = "turno";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(319, 153);
            label10.Name = "label10";
            label10.Size = new Size(17, 15);
            label10.TabIndex = 19;
            label10.Text = "id";
            // 
            // principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(textBox3);
            Controls.Add(textBox002);
            Controls.Add(textBox001);
            Controls.Add(listView1);
            Controls.Add(listar);
            Controls.Add(atualizar);
            Controls.Add(excluir);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "principal";
            Text = "principal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button excluir;
        private Button atualizar;
        private Button listar;
        private ListView listView1;
        private TextBox textBox001;
        private TextBox textBox002;
        private TextBox textBox3;
        private Label label8;
        private Label label9;
        private Label label10;
    }
}