namespace CHUmb
{
    partial class login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(login));
            nomUtilisateur = new TextBox();
            btnConnection = new Button();
            motDePasse = new TextBox();
            label1 = new Label();
            linkLabel1 = new LinkLabel();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // nomUtilisateur
            // 
            nomUtilisateur.BackColor = Color.White;
            nomUtilisateur.BorderStyle = BorderStyle.FixedSingle;
            nomUtilisateur.Cursor = Cursors.IBeam;
            nomUtilisateur.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nomUtilisateur.ForeColor = Color.Gray;
            nomUtilisateur.Location = new Point(296, 309);
            nomUtilisateur.MaximumSize = new Size(1000, 30);
            nomUtilisateur.MinimumSize = new Size(320, 30);
            nomUtilisateur.Name = "nomUtilisateur";
            nomUtilisateur.Size = new Size(350, 30);
            nomUtilisateur.TabIndex = 2;
            nomUtilisateur.TextChanged += nomUtilisateur_TextChanged;
            // 
            // btnConnection
            // 
            btnConnection.BackColor = Color.Black;
            btnConnection.Cursor = Cursors.Hand;
            btnConnection.FlatAppearance.BorderSize = 0;
            btnConnection.FlatStyle = FlatStyle.Flat;
            btnConnection.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConnection.ForeColor = Color.White;
            btnConnection.Location = new Point(296, 428);
            btnConnection.Name = "btnConnection";
            btnConnection.Size = new Size(350, 35);
            btnConnection.TabIndex = 5;
            btnConnection.Text = "Se connecter";
            btnConnection.UseVisualStyleBackColor = false;
            btnConnection.Click += btnConnection_Click;
            // 
            // motDePasse
            // 
            motDePasse.BackColor = Color.White;
            motDePasse.BorderStyle = BorderStyle.FixedSingle;
            motDePasse.Cursor = Cursors.IBeam;
            motDePasse.Location = new Point(296, 356);
            motDePasse.MaximumSize = new Size(1000, 30);
            motDePasse.MinimumSize = new Size(320, 30);
            motDePasse.Name = "motDePasse";
            motDePasse.Size = new Size(350, 30);
            motDePasse.TabIndex = 6;
            motDePasse.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(399, 231);
            label1.Name = "label1";
            label1.Size = new Size(145, 32);
            label1.TabIndex = 7;
            label1.Text = "Connection";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(506, 389);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(140, 17);
            linkLabel1.TabIndex = 8;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Mot de passe oubliée";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(345, 275);
            label2.Name = "label2";
            label2.Size = new Size(252, 15);
            label2.TabIndex = 9;
            label2.Text = "Veuillez insérer votre email ou mot de passe";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(215, 101);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(75, 82);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(296, 118);
            label3.Name = "label3";
            label3.Size = new Size(432, 45);
            label3.TabIndex = 11;
            label3.Text = "CHU - Mitsinjo-Betanimena";
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(942, 565);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(linkLabel1);
            Controls.Add(label1);
            Controls.Add(motDePasse);
            Controls.Add(nomUtilisateur);
            Controls.Add(btnConnection);
            FormBorderStyle = FormBorderStyle.None;
            Name = "login";
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox nomUtilisateur;
        private Button btnConnection;
        private TextBox motDePasse;
        private Label label1;
        private LinkLabel linkLabel1;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
    }
}
