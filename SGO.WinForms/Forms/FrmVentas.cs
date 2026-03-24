using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SGO.WinForms.Models;
using SGO.WinForms.DataLayers;

namespace SGO.WinForms.Forms
{
    public class FrmVentas : Form
    {
        private Usuario currentUser;
        private VentaDL ventaDL = new VentaDL();
        private ClienteDL clienteDL = new ClienteDL();
        private ProductoDL productoDL = new ProductoDL();

        private ComboBox cbClientes;
        private ComboBox cbProductos;
        private TextBox txtCantidad;
        private Button btnAgregar;
        private DataGridView gridCarrito;
        private Label lblTotal;
        private Button btnGenerarVenta;
        private DataGridView gridHistorial;

        private List<DetalleVenta> carrito = new List<DetalleVenta>();
        private List<Producto> productosDisponibles = new List<Producto>();

        public FrmVentas(Usuario user)
        {
            this.currentUser = user;
            InitializeComponent();
            LoadCombos();
            LoadHistorial();
        }

        private void InitializeComponent()
        {
            TabControl tabControl = new TabControl { Dock = DockStyle.Fill };
            TabPage tabFacturacion = new TabPage("Nueva Venta");
            TabPage tabHistorial = new TabPage("Historial de Ventas");
            tabControl.TabPages.Add(tabFacturacion);
            tabControl.TabPages.Add(tabHistorial);

            // --- TAB FACTURACION ---
            Panel panelTop = new Panel { Dock = DockStyle.Top, Height = 120, Padding = new Padding(10) };
            
            Label lblC = new Label { Text = "Cliente:", Location = new Point(10, 20), AutoSize = true };
            cbClientes = new ComboBox { Location = new Point(70, 15), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            
            Label lblP = new Label { Text = "Producto:", Location = new Point(10, 60), AutoSize = true };
            cbProductos = new ComboBox { Location = new Point(70, 55), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblQ = new Label { Text = "Cantidad:", Location = new Point(390, 60), AutoSize = true };
            txtCantidad = new TextBox { Location = new Point(460, 55), Width = 50, Text = "1" };

            btnAgregar = new Button { Text = "Agregar al Carrito", Location = new Point(530, 50), Width = 150, Height=30, BackColor = Color.LightSeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAgregar.Click += BtnAgregar_Click;

            panelTop.Controls.AddRange(new Control[] { lblC, cbClientes, lblP, cbProductos, lblQ, txtCantidad, btnAgregar });

            gridCarrito = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            Panel panelBottom = new Panel { Dock = DockStyle.Bottom, Height = 80, Padding = new Padding(10) };
            lblTotal = new Label { Text = "TOTAL: $0.00", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 20) };
            btnGenerarVenta = new Button { Text = "COMPLETAR VENTA", Location = new Point(400, 15), Width = 200, Height = 40, BackColor = Color.FromArgb(0, 122, 204), ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnGenerarVenta.Click += BtnGenerarVenta_Click;
            panelBottom.Controls.AddRange(new Control[] { lblTotal, btnGenerarVenta });

            tabFacturacion.Controls.Add(gridCarrito);
            tabFacturacion.Controls.Add(panelTop);
            tabFacturacion.Controls.Add(panelBottom);

            // --- TAB HISTORIAL ---
            gridHistorial = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            tabHistorial.Controls.Add(gridHistorial);

            this.Controls.Add(tabControl);
        }

        private void LoadCombos()
        {
            try
            {
                var clientes = clienteDL.GetAll();
                clientes.Insert(0, new Cliente { ID = 0, Nombre = "-- Consumidor Final --" });
                cbClientes.DataSource = clientes;
                cbClientes.DisplayMember = "Nombre";
                cbClientes.ValueMember = "ID";

                productosDisponibles = productoDL.GetAll();
                cbProductos.DataSource = productosDisponibles;
                cbProductos.DisplayMember = "Nombre";
                cbProductos.ValueMember = "ID";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LoadHistorial()
        {
            try { gridHistorial.DataSource = ventaDL.GetHistorial(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (cbProductos.SelectedItem == null) return;
            if (!int.TryParse(txtCantidad.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Cantidad inválida."); return;
            }

            var prod = (Producto)cbProductos.SelectedItem;
            if (prod.Stock < qty)
            {
                MessageBox.Show("Stock insuficiente. Stock actual: " + prod.Stock); return;
            }

            var det = new DetalleVenta
            {
                ProductoID = prod.ID,
                ProductoNombre = prod.Nombre,
                Cantidad = qty,
                PrecioUnitario = prod.Precio,
                SubTotal = qty * prod.Precio
            };

            carrito.Add(det);
            RefreshCarrito();
        }

        private void RefreshCarrito()
        {
            gridCarrito.DataSource = null;
            gridCarrito.DataSource = carrito.Select(c => new { 
                Producto = c.ProductoNombre, 
                Cantidad = c.Cantidad, 
                Precio = (decimal)c.PrecioUnitario, 
                SubTotal = (decimal)c.SubTotal 
            }).ToList();

            decimal total = carrito.Sum(c => c.SubTotal);
            lblTotal.Text = $"TOTAL: ${total:F2}";
        }

        private void BtnGenerarVenta_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0) { MessageBox.Show("El carrito está vacío."); return; }

            int clientId = (int)cbClientes.SelectedValue;
            decimal total = carrito.Sum(c => c.SubTotal);

            Venta v = new Venta
            {
                ClienteID = clientId > 0 ? clientId : (int?)null,
                Total = total,
                Detalles = this.carrito
            };

            try
            {
                int numFactura = ventaDL.GenerarVenta(v);
                MessageBox.Show($"¡Venta procesada con éxito!\nNro de Factura: {numFactura}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                carrito.Clear();
                RefreshCarrito();
                LoadCombos(); // Recargar stock
                LoadHistorial();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error al generar venta"); }
        }
    }
}
