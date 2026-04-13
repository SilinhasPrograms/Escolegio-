namespace atividadepratica
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbNomeAluno = new Label();
            lbEmailAluno = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            txtCadastroPrin = new Label();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lbNomeAluno
            // 
            lbNomeAluno.AutoSize = true;
            lbNomeAluno.Location = new Point(59, 108);
            lbNomeAluno.Name = "lbNomeAluno";
            lbNomeAluno.Size = new Size(40, 15);
            lbNomeAluno.TabIndex = 0;
            lbNomeAluno.Text = "Nome";
            // 
            // lbEmailAluno
            // 
            lbEmailAluno.AutoSize = true;
            lbEmailAluno.Location = new Point(59, 147);
            lbEmailAluno.Name = "lbEmailAluno";
            lbEmailAluno.Size = new Size(36, 15);
            lbEmailAluno.TabIndex = 1;
            lbEmailAluno.Text = "Email";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(127, 105);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(127, 144);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 3;
            // 
            // txtCadastroPrin
            // 
            txtCadastroPrin.AutoSize = true;
            txtCadastroPrin.Font = new Font("Segoe UI", 22F);
            txtCadastroPrin.Location = new Point(127, 29);
            txtCadastroPrin.Name = "txtCadastroPrin";
            txtCadastroPrin.Size = new Size(144, 41);
            txtCadastroPrin.TabIndex = 4;
            txtCadastroPrin.Text = "Cadastro ";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(46, 237);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(299, 150);
            dataGridView1.TabIndex = 5;
            // 
            // button1
            // 
            button1.Location = new Point(261, 143);
            button1.Name = "button1";
            button1.Size = new Size(75, 24);
            button1.TabIndex = 6;
            button1.Text = "Cadastrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(375, 450);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(txtCadastroPrin);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lbEmailAluno);
            Controls.Add(lbNomeAluno);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbNomeAluno;
        private Label lbEmailAluno;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label txtCadastroPrin;
        private DataGridView dataGridView1;
        private Button button1;
    }
}
