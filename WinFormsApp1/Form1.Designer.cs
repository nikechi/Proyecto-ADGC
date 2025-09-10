namespace WinFormsApp1
{
    partial class Inicio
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
            button1 = new Button();
            nom = new Label();
            textBox1 = new TextBox();
            contra = new Label();
            textBox2 = new TextBox();
            nom1 = new Label();
            label1 = new Label();
            label2 = new Label();
            linkLabel1 = new LinkLabel();
            lblMensaje = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(382, 268);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "Aceptar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // nom
            // 
            nom.AutoSize = true;
            nom.Font = new Font("Britannic Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nom.Location = new Point(323, 38);
            nom.Name = "nom";
            nom.Size = new Size(233, 27);
            nom.TabIndex = 1;
            nom.Text = "¡Bienvenido a ADGC!";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(364, 133);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(148, 23);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // contra
            // 
            contra.AutoSize = true;
            contra.Font = new Font("Britannic Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contra.Location = new Point(290, 178);
            contra.Name = "contra";
            contra.Size = new Size(69, 14);
            contra.TabIndex = 3;
            contra.Text = "contraseña:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(364, 174);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(148, 23);
            textBox2.TabIndex = 4;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // nom1
            // 
            nom1.AutoSize = true;
            nom1.Font = new Font("Britannic Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nom1.Location = new Point(308, 137);
            nom1.Name = "nom1";
            nom1.Size = new Size(50, 14);
            nom1.TabIndex = 5;
            nom1.Text = "nombre:";
            nom1.Click += nom1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Britannic Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(365, 85);
            label2.Name = "label2";
            label2.Size = new Size(121, 17);
            label2.TabIndex = 7;
            label2.Text = "Inicio de Sesión";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(358, 232);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(128, 15);
            linkLabel1.TabIndex = 8;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "¿Olvido su contraseña?";
            linkLabel1.VisitedLinkColor = Color.Black;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Britannic Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMensaje.Location = new Point(407, 209);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(0, 14);
            lblMensaje.TabIndex = 9;
            lblMensaje.Visible = false;
            // 
            // Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMensaje);
            Controls.Add(linkLabel1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(nom1);
            Controls.Add(textBox2);
            Controls.Add(contra);
            Controls.Add(textBox1);
            Controls.Add(nom);
            Controls.Add(button1);
            Name = "Inicio";
            Text = "Inicio de Sesión";
            Load += Inicio_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label nom;
        private TextBox textBox1;
        private Label contra;
        private TextBox textBox2;
        private Label nom1;
        private Label label1;
        private Label label2;
        private LinkLabel linkLabel1;
        private Label lblMensaje;
    }
}
