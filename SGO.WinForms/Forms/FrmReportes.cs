using System;
using System.Drawing;
using System.Windows.Forms;
using SGO.WinForms.DataLayers;

namespace SGO.WinForms.Forms
{
    public class FrmReportes : Form
    {
        private ReporteDL repDL = new ReporteDL();
        
        private DataGridView gridVentas;
        private DataGridView gridProductos;
        private DataGridView gridClientes;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFin;
        private Label lblIngresoTotal;

        public FrmReportes()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.WhiteSmoke;

            // Panel superior
            Panel panelTop = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.White, Padding = new Padding(10) };
            
            Label lblTitle = new Label { Text = "Dashboard de Reportes", Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(10, 10), ForeColor = Color.FromArgb(51, 51, 76) };
            
            lblIngresoTotal = new Label { Text = "Ingreso Histórico Total: $0.00", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.Green, AutoSize = true, Location = new Point(10, 55) };

            Label lblI = new Label { Text = "Desde:", Location = new Point(350, 55), AutoSize=true };
            dtpInicio = new DateTimePicker { Location = new Point(410, 50), Format = DateTimePickerFormat.Short, Width = 100 };
            
            Label lblF = new Label { Text = "Hasta:", Location = new Point(530, 55), AutoSize = true };
            dtpFin = new DateTimePicker { Location = new Point(580, 50), Format = DateTimePickerFormat.Short, Width = 100 };

            Button btnFiltrar = new Button { Text = "Filtrar Ventas", Location = new Point(700, 48), Height = 30, BackColor = Color.FromArgb(0, 150, 136), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnFiltrar.Click += BtnFiltrar_Click;

            panelTop.Controls.AddRange(new Control[] { lblTitle, lblIngresoTotal, lblI, dtpInicio, lblF, dtpFin, btnFiltrar });

            // Contenedor principal
            TableLayoutPanel tablePanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(10)
            };
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            // Section 1: Ventas en Periodo (Ocupa dos columnas o una arriba)
            GroupBox gbVentas = new GroupBox { Text = "Ventas por Periodo", Dock = DockStyle.Fill };
            gridVentas = CreateGrid();
            gbVentas.Controls.Add(gridVentas);
            tablePanel.Controls.Add(gbVentas, 0, 0);
            tablePanel.SetColumnSpan(gbVentas, 2);

            // Section 2: Productos más vendidos
            GroupBox gbProd = new GroupBox { Text = "Top 5 Productos Más Vendidos", Dock = DockStyle.Fill };
            gridProductos = CreateGrid();
            gbProd.Controls.Add(gridProductos);
            tablePanel.Controls.Add(gbProd, 0, 1);

            // Section 3: Clientes Frecuentes
            GroupBox gbCli = new GroupBox { Text = "Top 5 Clientes Frecuentes", Dock = DockStyle.Fill };
            gridClientes = CreateGrid();
            gbCli.Controls.Add(gridClientes);
            tablePanel.Controls.Add(gbCli, 1, 1);

            this.Controls.Add(tablePanel);
            this.Controls.Add(panelTop);
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };
        }

        private void LoadData()
        {
            try
            {
                // Un mes atras por defecto
                dtpInicio.Value = DateTime.Now.AddMonths(-1);
                dtpFin.Value = DateTime.Now;

                FilterVentas();
                
                gridProductos.DataSource = repDL.GetProductosMasVendidos(5);
                gridClientes.DataSource = repDL.GetClientesMasFrecuentes(5);

                decimal total = repDL.GetTotalIngresosHistorial();
                lblIngresoTotal.Text = $"Ingreso Histórico Total: ${total:F2}";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnFiltrar_Click(object sender, EventArgs e)
        {
            FilterVentas();
        }

        private void FilterVentas()
        {
            try { gridVentas.DataSource = repDL.GetVentasPorPeriodo(dtpInicio.Value, dtpFin.Value); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
