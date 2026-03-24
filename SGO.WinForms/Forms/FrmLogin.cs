using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SGO.WinForms.DataLayers;
using SGO.WinForms.Models;

namespace SGO.WinForms.Forms
{
    public class FrmLogin : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnClose;
        private Label lblTitle;
        private Label lblError;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnClose = new Button();
            this.lblTitle = new Label();
            this.lblError = new Label();
            Label lblUser = new Label();
            Label lblPass = new Label();
            Panel panelLeft = new Panel();
            Label lblLogo = new Label();

            this.SuspendLayout();

            // Panel Left (Decorativo)
            panelLeft.BackColor = Color.FromArgb(0, 122, 204);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Width = 250;
            
            lblLogo.Text = "SGO\nÓPTICA";
            lblLogo.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.AutoSize = false;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Dock = DockStyle.Fill;
            panelLeft.Controls.Add(lblLogo);

            // Title
            this.lblTitle.Text = "INICIAR SESIÓN";
            this.lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.DimGray;
            this.lblTitle.Location = new Point(350, 40);
            this.lblTitle.AutoSize = true;

            // Labels
            lblUser.Text = "USUARIO";
            lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUser.ForeColor = Color.Gray;
            lblUser.Location = new Point(320, 120);
            lblUser.AutoSize = true;

            lblPass.Text = "CONTRASEÑA";
            lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblPass.ForeColor = Color.Gray;
            lblPass.Location = new Point(320, 190);
            lblPass.AutoSize = true;

            // TextBoxes
            this.txtUsername.Location = new Point(320, 145);
            this.txtUsername.Width = 350;
            this.txtUsername.Font = new Font("Segoe UI", 12F);
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;

            this.txtPassword.Location = new Point(320, 215);
            this.txtPassword.Width = 350;
            this.txtPassword.Font = new Font("Segoe UI", 12F);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.BorderStyle = BorderStyle.FixedSingle;

            // Error Label
            this.lblError.Text = "Usuario o contraseña incorrectos";
            this.lblError.ForeColor = Color.Red;
            this.lblError.Font = new Font("Segoe UI", 9F);
            this.lblError.Location = new Point(320, 250);
            this.lblError.AutoSize = true;
            this.lblError.Visible = false;

            // Button Login
            this.btnLogin.Text = "ACCEDER";
            this.btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnLogin.Location = new Point(320, 280);
            this.btnLogin.Width = 350;
            this.btnLogin.Height = 40;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += BtnLogin_Click;

            // Button Close
            this.btnClose.Text = "X";
            this.btnClose.ForeColor = Color.DimGray;
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnClose.Location = new Point(740, 5);
            this.btnClose.Size = new Size(35, 35);
            this.btnClose.Cursor = Cursors.Hand;
            this.btnClose.Click += (s, e) => Application.Exit();

            // Form
            this.ClientSize = new Size(780, 380);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240); // Soft Light Gray Background
            
            // Allow drag
            this.MouseDown += FrmLogin_MouseDown;

            this.Controls.Add(panelLeft);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnClose);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Dragging logical imports
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private void FrmLogin_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                lblError.Text = "Por favor ingrese usuario y contraseña.";
                lblError.Visible = true;
                return;
            }

            try
            {
                UsuarioDL usuarioDL = new UsuarioDL();
                Usuario loggedUser = usuarioDL.Login(user, pass);

                if (loggedUser != null)
                {
                    // Ir al menú principal
                    FrmMainMenu mainMenu = new FrmMainMenu(loggedUser);
                    mainMenu.Show();
                    this.Hide();
                }
                else
                {
                    lblError.Text = "Usuario o contraseña incorrectos.";
                    lblError.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
