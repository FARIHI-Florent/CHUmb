namespace CHUmb
{
    partial class chumb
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(chumb));
            panelGauche = new Panel();
            btn_Historique = new Button();
            logOut = new Button();
            btn_Declaration = new Button();
            btn_TableauDeBord = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panelMilieu = new Panel();
            panelGauche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelGauche
            // 
            panelGauche.BackColor = Color.FromArgb(237, 234, 231);
            panelGauche.Controls.Add(btn_Historique);
            panelGauche.Controls.Add(logOut);
            panelGauche.Controls.Add(btn_Declaration);
            panelGauche.Controls.Add(btn_TableauDeBord);
            panelGauche.Controls.Add(label1);
            panelGauche.Controls.Add(pictureBox1);
            panelGauche.Dock = DockStyle.Left;
            panelGauche.Location = new Point(0, 0);
            panelGauche.Name = "panelGauche";
            panelGauche.Size = new Size(222, 679);
            panelGauche.TabIndex = 0;
            // 
            // btn_Historique
            // 
            btn_Historique.Location = new Point(2, 171);
            btn_Historique.Name = "btn_Historique";
            btn_Historique.Size = new Size(219, 35);
            btn_Historique.TabIndex = 5;
            btn_Historique.Text = "Historique";
            btn_Historique.UseVisualStyleBackColor = true;
            btn_Historique.Click += Btn_Historique_Click;
            // 
            // logOut
            // 
            logOut.Location = new Point(3, 614);
            logOut.Name = "logOut";
            logOut.Size = new Size(219, 35);
            logOut.TabIndex = 4;
            logOut.Text = "Déconnection";
            logOut.UseVisualStyleBackColor = true;
            // 
            // btn_Declaration
            // 
            btn_Declaration.Location = new Point(3, 130);
            btn_Declaration.Name = "btn_Declaration";
            btn_Declaration.Size = new Size(219, 35);
            btn_Declaration.TabIndex = 3;
            btn_Declaration.Text = "Declaration";
            btn_Declaration.UseVisualStyleBackColor = true;
            btn_Declaration.Click += Btn_Declaration_Click;
            // 
            // btn_TableauDeBord
            // 
            btn_TableauDeBord.Location = new Point(3, 90);
            btn_TableauDeBord.Name = "btn_TableauDeBord";
            btn_TableauDeBord.Size = new Size(219, 35);
            btn_TableauDeBord.TabIndex = 2;
            btn_TableauDeBord.Text = "Tableau de bord";
            btn_TableauDeBord.UseVisualStyleBackColor = true;
            btn_TableauDeBord.Click += Btn_TableauDeBord_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 19);
            label1.Name = "label1";
            label1.Size = new Size(177, 17);
            label1.TabIndex = 1;
            label1.Text = "CHU - Mitsinjo-Betanimena";
            //label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(7, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(27, 27);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panelMilieu
            // 
            panelMilieu.BackColor = Color.White;
            panelMilieu.Location = new Point(228, 5);
            panelMilieu.Name = "panelMilieu";
            panelMilieu.Size = new Size(885, 669);
            panelMilieu.TabIndex = 1;
            //panelMilieu.Paint += panelMilieu_Paint;
            // 
            // chumb
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 234, 231);
            ClientSize = new Size(1119, 679);
            Controls.Add(panelMilieu);
            Controls.Add(panelGauche);
            FormBorderStyle = FormBorderStyle.None;
            Name = "chumb";
            Text = "chumb";
            Load += chumb_Load_1;
            panelGauche.ResumeLayout(false);
            panelGauche.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelGauche;
        private Panel panelMilieu;
        private Label label1;
        private PictureBox pictureBox1;
        private Button btn_Declaration;
        private Button btn_TableauDeBord;
        private Button logOut;
        private Button btn_Historique;
    }
}