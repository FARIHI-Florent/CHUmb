using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CHUmb
{
    public partial class chumb : Form
    {
        public chumb()
        {
            InitializeComponent();
            loadform(new form_TDB());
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

        public void loadform(object Form)
        {
            if (this.panelMilieu.Controls.Count > 0)
                this.panelMilieu.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.panelMilieu.Controls.Add(f);
            this.panelMilieu.Tag = f;
            f.Show();
        }

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private void chumb_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void panelMilieu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chumb_Load(object sender, EventArgs e)
        {

        }

        private void chumb_Load_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Btn_TableauDeBord_Click(object sender, EventArgs e)
        {
            loadform(new form_TDB());
        }

        private void Btn_Declaration_Click(object sender, EventArgs e)
        {
            loadform(new form_DECLARATION());
        }

        private void Btn_Historique_Click(object sender, EventArgs e)
        {
            loadform(new form_Historique());
        }
    }
}
