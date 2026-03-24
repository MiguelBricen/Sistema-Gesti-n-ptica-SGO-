using System;
using System.Drawing;
using System.Windows.Forms;
using SGO.WinForms.Models;

namespace SGO.WinForms.Forms
{
    public class FrmMainMenu : Form
    {
        private Usuario currentUser;
        private Panel panelMenu;
        private Panel panelTitleBar;
        private Panel panelDesktop;
        private Label lblTitle;
        private Label lblLogo;

        public FrmMainMenu(Usuario user)
        {
            this.currentUser = user;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.panelMenu = new Panel();
            this.panelTitleBar = new Panel();
            this.panelDesktop = new Panel();
            this.lblTitle = new Label();
            this.lblLogo = new Label();

            Button btnClients = CreateMenuButton("CLIENTES");
            btnClients.Click += (s, e) => OpenChildForm(new FrmClientes(), btnClients);

            Button btnProducts = CreateMenuButton("PRODUCTOS");
            btnProducts.Click += (s, e) => OpenChildForm(new FrmProductos(), btnProducts);

            Button btnSales = CreateMenuButton("VENTAS");
            btnSales.Click += (s, e) => OpenChildForm(new FrmVentas(currentUser), btnSales);

            Button btnReports = CreateMenuButton("REPORTES");
            btnReports.Click += (s, e) => OpenChildForm(new FrmReportes(), btnReports);

            Button btnLogout = new Button();
            btnLogout.Text = "CERRAR SESIÓN";
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Height = 60;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnLogout.Click += BtnLogout_Click;

            // Setup Panel Menu
            this.panelMenu.BackColor = Color.FromArgb(51, 51, 76);
            this.panelMenu.Dock = DockStyle.Left;
            this.panelMenu.Width = 220;
            
            Panel panelLogo = new Panel();
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Height = 80;
            panelLogo.BackColor = Color.FromArgb(39, 39, 58);
            
            lblLogo.Text = "SGO ÓPTICA";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            panelLogo.Controls.Add(lblLogo);

            this.panelMenu.Controls.Add(btnLogout);
            this.panelMenu.Controls.Add(btnReports);
            this.panelMenu.Controls.Add(btnSales);
            this.panelMenu.Controls.Add(btnProducts);
            this.panelMenu.Controls.Add(btnClients);
            this.panelMenu.Controls.Add(panelLogo);

            // Title Bar
            this.panelTitleBar.BackColor = Color.FromArgb(0, 150, 136);
            this.panelTitleBar.Dock = DockStyle.Top;
            this.panelTitleBar.Height = 80;

            this.lblTitle.Text = "INICIO";
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            
            Button btnClose = new Button();
            btnClose.Text = "X";
            btnClose.Dock = DockStyle.Right;
            btnClose.Width = 40;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.ForeColor = Color.White;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => Application.Exit();

            Label lblUserInfo = new Label();
            lblUserInfo.Text = $"Usuario: {currentUser.Username} | Rol: {currentUser.Rol}";
            lblUserInfo.ForeColor = Color.White;
            lblUserInfo.Font = new Font("Segoe UI", 10F);
            lblUserInfo.AutoSize = true;
            lblUserInfo.Location = new Point(10, 30);

            this.panelTitleBar.Controls.Add(this.lblTitle);
            this.panelTitleBar.Controls.Add(btnClose);
            this.panelTitleBar.Controls.Add(lblUserInfo);

            // Desktop Panel
            this.panelDesktop.Dock = DockStyle.Fill;
            this.panelDesktop.BackColor = Color.White;

            Label lblWelcome = new Label();
            lblWelcome.Text = "Bienvenido al Sistema de Gestión Óptica";
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Regular);
            lblWelcome.AutoSize = false;
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.ForeColor = Color.LightGray;
            this.panelDesktop.Controls.Add(lblWelcome);

            // Setup Form
            this.ClientSize = new Size(1100, 650);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panelTitleBar);
            this.Controls.Add(this.panelMenu);
        }

        private Button CreateMenuButton(string text)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Dock = DockStyle.Top;
            btn.Height = 60;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.Gainsboro;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private Form activeForm = null;
        private void OpenChildForm(Form childForm, Button btnSender)
        {
            if (activeForm != null) activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.panelDesktop.Controls.Add(childForm);
            this.panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblTitle.Text = btnSender.Text;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            FrmLogin login = new FrmLogin();
            login.Show();
        }
    }
}
