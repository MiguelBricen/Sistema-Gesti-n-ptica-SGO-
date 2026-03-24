using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SGO.WinForms.Models;
using SGO.WinForms.DataLayers;

namespace SGO.WinForms.Forms
{
    public class FrmClientes : Form
    {
        private ClienteDL clientDL = new ClienteDL();
        private List<Cliente> allClients = new List<Cliente>();
        
        private DataGridView gridClients;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtCedula;
        private TextBox txtDireccion;
        private TextBox txtBuscar; // Barra de búsqueda
        
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Panel panelForm;
        private Label lblTitle;
        private Label lblNom;
        private Label lblCedula;
        private Label lblTel;
        private Label lblDir;
        private Panel panelTop;
        private Label lblSearchIcon;
        private int currentID = 0;

        public FrmClientes()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            gridClients = new DataGridView();
            txtNombre = new TextBox();
            txtTelefono = new TextBox();
            txtCedula = new TextBox();
            txtDireccion = new TextBox();
            txtBuscar = new TextBox();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            panelForm = new Panel();
            lblTitle = new Label();
            lblNom = new Label();
            lblCedula = new Label();
            lblTel = new Label();
            lblDir = new Label();
            panelTop = new Panel();
            lblSearchIcon = new Label();
            ((System.ComponentModel.ISupportInitialize)gridClients).BeginInit();
            panelForm.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // gridClients
            // 
            gridClients.AllowUserToAddRows = false;
            gridClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridClients.ColumnHeadersHeight = 29;
            gridClients.Dock = DockStyle.Fill;
            gridClients.Location = new Point(0, 0);
            gridClients.MultiSelect = false;
            gridClients.Name = "gridClients";
            gridClients.ReadOnly = true;
            gridClients.RowHeadersWidth = 51;
            gridClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridClients.Size = new Size(1116, 681);
            gridClients.TabIndex = 0;
            gridClients.CellDoubleClick += GridClients_CellDoubleClick;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(40, 236);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(260, 27);
            txtNombre.TabIndex = 2;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(28, 103);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(260, 27);
            txtTelefono.TabIndex = 6;
            // 
            // txtCedula
            // 
            txtCedula.Location = new Point(28, 153);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(260, 27);
            txtCedula.TabIndex = 4;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(10, 203);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(260, 27);
            txtDireccion.TabIndex = 8;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.Location = new Point(90, 18);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(400, 30);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(0, 150, 136);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(27, 281);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(260, 35);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.IndianRed;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(10, 40);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(125, 35);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.LightGray;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Location = new Point(145, 40);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(125, 35);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += BtnLimpiar_Click;
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.WhiteSmoke;
            panelForm.Controls.Add(lblTitle);
            panelForm.Controls.Add(lblNom);
            panelForm.Controls.Add(txtNombre);
            panelForm.Controls.Add(lblCedula);
            panelForm.Controls.Add(txtCedula);
            panelForm.Controls.Add(lblTel);
            panelForm.Controls.Add(txtTelefono);
            panelForm.Controls.Add(lblDir);
            panelForm.Controls.Add(txtDireccion);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnEliminar);
            panelForm.Controls.Add(btnLimpiar);
            panelForm.Dock = DockStyle.Right;
            panelForm.Location = new Point(1116, 0);
            panelForm.Name = "panelForm";
            panelForm.Padding = new Padding(10);
            panelForm.Size = new Size(300, 681);
            panelForm.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            // 
            // lblNom
            // 
            lblNom.Location = new Point(0, 0);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(100, 23);
            lblNom.TabIndex = 1;
            // 
            // lblCedula
            // 
            lblCedula.Location = new Point(0, 0);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(100, 23);
            lblCedula.TabIndex = 3;
            // 
            // lblTel
            // 
            lblTel.Location = new Point(0, 0);
            lblTel.Name = "lblTel";
            lblTel.Size = new Size(100, 23);
            lblTel.TabIndex = 5;
            // 
            // lblDir
            // 
            lblDir.Location = new Point(0, 0);
            lblDir.Name = "lblDir";
            lblDir.Size = new Size(100, 23);
            lblDir.TabIndex = 7;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblSearchIcon);
            panelTop.Controls.Add(txtBuscar);
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(200, 100);
            panelTop.TabIndex = 1;
            // 
            // lblSearchIcon
            // 
            lblSearchIcon.Location = new Point(0, 0);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(100, 23);
            lblSearchIcon.TabIndex = 0;
            // 
            // FrmClientes
            // 
            ClientSize = new Size(1416, 681);
            Controls.Add(gridClients);
            Controls.Add(panelTop);
            Controls.Add(panelForm);
            Name = "FrmClientes";
            ((System.ComponentModel.ISupportInitialize)gridClients).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        private void LoadData()
        {
            try
            {
                allClients = clientDL.GetAll();
                FilterGrid("");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void FilterGrid(string searchTerm)
        {
            var filtered = allClients;
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                filtered = allClients.Where(c => 
                    (c.Nombre != null && c.Nombre.ToLower().Contains(searchTerm)) || 
                    (c.Cedula != null && c.Cedula.ToLower().Contains(searchTerm))
                ).ToList();
            }

            gridClients.DataSource = null;
            gridClients.DataSource = filtered;

            // Ocultar ID, Frecuencia y Fecha Registro
            if (gridClients.Columns.Contains("ID")) gridClients.Columns["ID"].Visible = false;
            if (gridClients.Columns.Contains("Frecuencia")) gridClients.Columns["Frecuencia"].Visible = false;
            if (gridClients.Columns.Contains("FechaRegistro")) gridClients.Columns["FechaRegistro"].Visible = false;
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            FilterGrid(txtBuscar.Text);
        }

        private void GridClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                currentID = Convert.ToInt32(gridClients.Rows[e.RowIndex].Cells["ID"].Value);
                txtNombre.Text = gridClients.Rows[e.RowIndex].Cells["Nombre"].Value?.ToString();
                txtCedula.Text = gridClients.Rows[e.RowIndex].Cells["Cedula"].Value?.ToString();
                txtTelefono.Text = gridClients.Rows[e.RowIndex].Cells["Telefono"].Value?.ToString();
                txtDireccion.Text = gridClients.Rows[e.RowIndex].Cells["Direccion"].Value?.ToString();
                
                btnGuardar.Text = "Actualizar";
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            currentID = 0;
            txtNombre.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            btnGuardar.Text = "Guardar";
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es requerido.");
                return;
            }

            Cliente c = new Cliente
            {
                ID = currentID,
                Nombre = txtNombre.Text,
                Cedula = txtCedula.Text,
                Telefono = txtTelefono.Text,
                Direccion = txtDireccion.Text
            };

            try
            {
                if (currentID == 0) clientDL.Insert(c);
                else clientDL.Update(c);
                
                BtnLimpiar_Click(sender, e);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (gridClients.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(gridClients.SelectedRows[0].Cells["ID"].Value);
                        clientDL.Delete(id);
                        LoadData();
                        BtnLimpiar_Click(sender, e);
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
                }
            }
            else { MessageBox.Show("Seleccione una fila para eliminar."); }
        }
    }
}
