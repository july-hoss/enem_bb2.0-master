namespace enem_bb2._0
{
    partial class login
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
            login01 = new Button();
            label1 = new Label();
            label2 = new Label();
            textBox02 = new TextBox();
            textBox01 = new TextBox();
            SuspendLayout();
            // 
            // login01
            // 
            login01.Location = new Point(532, 211);
            login01.Name = "login01";
            login01.Size = new Size(75, 23);
            login01.TabIndex = 0;
            login01.Text = "entrar";
            login01.UseVisualStyleBackColor = true;
            login01.Click += login01_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(352, 124);
            label1.Name = "label1";
            label1.Size = new Size(24, 15);
            label1.TabIndex = 1;
            label1.Text = "cpf";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(352, 237);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 2;
            label2.Text = "nome";
            // 
            // textBox02
            // 
            textBox02.Location = new Point(352, 142);
            textBox02.Name = "textBox02";
            textBox02.Size = new Size(100, 23);
            textBox02.TabIndex = 4;
            // 
            // textBox01
            // 
            textBox01.Location = new Point(352, 255);
            textBox01.Name = "textBox01";
            textBox01.Size = new Size(100, 23);
            textBox01.TabIndex = 3;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox02);
            Controls.Add(textBox01);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(login01);
            Name = "login";
            Text = "login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button login01;
        private Label label1;
        private Label label2;
        private TextBox textBox02;
        private TextBox textBox01;
    }
}