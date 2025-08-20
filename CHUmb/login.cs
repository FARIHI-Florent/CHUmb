using System.Runtime.InteropServices;
using System;
using System.Drawing;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace CHUmb
{
    public partial class login : Form
    {

        public login()
        {
            InitializeComponent();
            this.Load += login_Load; 
            this.StartPosition = FormStartPosition.CenterScreen;
            

        }

        // Ombre + border radius
        // Import DWM API
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll")]
        public static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        [StructLayout(LayoutKind.Sequential)]
        public struct MARGINS
        {
            public int Left;
            public int Right;
            public int Top;
            public int Bottom;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (Environment.OSVersion.Version.Major >= 6) // Vista et + supportent DWM
            {
                int val = 2; // 2 = activer l'ombre
                DwmSetWindowAttribute(this.Handle, 2, ref val, sizeof(int));

                MARGINS margins = new MARGINS()
                {
                    Left = 1,
                    Right = 1,
                    Top = 1,
                    Bottom = 1
                };

                DwmExtendFrameIntoClientArea(this.Handle, ref margins);
            }

        }


        private void RemovePlaceholder(object sender, EventArgs e)
        {
            if (nomUtilisateur.Text == "votreemail@gmail.com")
            {
                nomUtilisateur.Text = "";
                nomUtilisateur.ForeColor = Color.Black;
            }
            if (motDePasse.Text == "****")
            {
                motDePasse.Text = "";
                motDePasse.ForeColor = Color.Black;
            }
        }

        private void SetPlaceholder(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nomUtilisateur.Text))
            {
                nomUtilisateur.Text = "votreemail@gmail.com";
                nomUtilisateur.ForeColor = Color.Gray;
            }
            if (string.IsNullOrWhiteSpace(motDePasse.Text))
            {
                motDePasse.Text = "****";
                motDePasse.ForeColor = Color.Gray;
            }
        }
        private void login_Load(object sender, EventArgs e)
        {
            // Texte par défaut
            nomUtilisateur.Text = "votreemail@gmail.com";
            nomUtilisateur.ForeColor = Color.Black;
            motDePasse.Text = "****";
            motDePasse.ForeColor = Color.Black;

            // Abonnement aux événements
            nomUtilisateur.GotFocus += RemovePlaceholder;
            nomUtilisateur.LostFocus += SetPlaceholder;
            motDePasse.GotFocus += RemovePlaceholder;
            motDePasse.LostFocus += SetPlaceholder;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void nomUtilisateur_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnConnection_Click(object sender, EventArgs e)
        {
            DataBaseChu conn = new DataBaseChu();
            MySqlConnection connection = conn.connection;

            try
            {
                connection.Open();
                String query = "SELECT * FROM Utilisateur WHERE login = @nom AND motDePasse = @passwords";
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@nom", nomUtilisateur.Text);
                cmd.Parameters.AddWithValue("@passwords", motDePasse.Text);

                MySqlDataReader resultats = cmd.ExecuteReader();

                if (resultats.Read())
                {
                    chumb form = new chumb();
                    form.Show();
                    this.SetTopLevel(false);

                }
                else
                {
                    MessageBox.Show("Mot de passe ou nom d'utilisateur incorrecte ", "Erreur de connection");
                }

                resultats.Close();
                connection.Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur SQL : " + ex.Message, "Erreur");
            }
        }
    }
}
