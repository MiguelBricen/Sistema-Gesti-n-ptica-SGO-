using System;
using System.Drawing;
using System.Windows.Forms;
using SGO.WinForms.Models;
using SGO.WinForms.DataLayers;

namespace SGO.WinForms.Forms
{
    public class FrmProductos : Form
    {
        private ProductoDL prodDL = new ProductoDL();
        private DataGridView gridProds;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private TextBox txtCategoria;
        private Button btnGuardar;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Panel panelForm;
        private Label lblTitle;
        private Label lblCod;
        private Label lblNom;
        private Label lblDesc;
        private Label lblPre;
        private Label lblStock;
        private Label lblCat;
        private int currentID = 0;

        public FrmProductos()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            gridProds = new DataGridView();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            txtPrecio = new TextBox();
            txtStock = new TextBox();
            txtCategoria = new TextBox();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            panelForm = new Panel();
            lblTitle = new Label();
            lblCod = new Label();
            lblNom = new Label();
            lblDesc = new Label();
            lblPre = new Label();
            lblStock = new Label();
            lblCat = new Label();
            ((System.ComponentModel.ISupportInitialize)gridProds).BeginInit();
            panelForm.SuspendLayout();
            SuspendLayout();
            // 
            // gridProds
            // 
            gridProds.AllowUserToAddRows = false;
            gridProds.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridProds.ColumnHeadersHeight = 29;
            gridProds.Dock = DockStyle.Fill;
            gridProds.Location = new Point(0, 0);
            gridProds.MultiSelect = false;
            gridProds.Name = "gridProds";
            gridProds.ReadOnly = true;
            gridProds.RowHeadersWidth = 51;
            gridProds.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProds.Size = new Size(0, 253);
            gridProds.TabIndex = 0;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(10, 40);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(280, 27);
            txtCodigo.TabIndex = 2;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(10, 40);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(280, 27);
            txtNombre.TabIndex = 4;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(10, 40);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(280, 27);
            txtDescripcion.TabIndex = 6;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(10, 40);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(135, 27);
            txtPrecio.TabIndex = 8;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(155, 40);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(135, 27);
            txtStock.TabIndex = 10;
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(10, 40);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(280, 27);
            txtCategoria.TabIndex = 12;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(0, 150, 136);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(10, 40);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(135, 35);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += BtnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.Goldenrod;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(155, 40);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(135, 35);
            btnEditar.TabIndex = 14;
            btnEditar.Text = "Seleccionar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += BtnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.IndianRed;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(10, 40);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(135, 35);
            btnEliminar.TabIndex = 15;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.LightGray;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Location = new Point(155, 40);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(135, 35);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += BtnLimpiar_Click;
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.WhiteSmoke;
            panelForm.Controls.Add(lblTitle);
            panelForm.Controls.Add(lblCod);
            panelForm.Controls.Add(txtCodigo);
            panelForm.Controls.Add(lblNom);
            panelForm.Controls.Add(txtNombre);
            panelForm.Controls.Add(lblDesc);
            panelForm.Controls.Add(txtDescripcion);
            panelForm.Controls.Add(lblPre);
            panelForm.Controls.Add(txtPrecio);
            panelForm.Controls.Add(lblStock);
            panelForm.Controls.Add(txtStock);
            panelForm.Controls.Add(lblCat);
            panelForm.Controls.Add(txtCategoria);
            panelForm.Controls.Add(btnGuardar);
            panelForm.Controls.Add(btnEditar);
            panelForm.Controls.Add(btnEliminar);
            panelForm.Controls.Add(btnLimpiar);
            panelForm.Dock = DockStyle.Right;
            panelForm.Location = new Point(-38, 0);
            panelForm.Name = "panelForm";
            panelForm.Padding = new Padding(10);
            panelForm.Size = new Size(320, 253);
            panelForm.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            // 
            // lblCod
            // 
            lblCod.Location = new Point(0, 0);
            lblCod.Name = "lblCod";
            lblCod.Size = new Size(100, 23);
            lblCod.TabIndex = 1;
            // 
            // lblNom
            // 
            lblNom.Location = new Point(0, 0);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(100, 23);
            lblNom.TabIndex = 3;
            // 
            // lblDesc
            // 
            lblDesc.Location = new Point(0, 0);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(100, 23);
            lblDesc.TabIndex = 5;
            // 
            // lblPre
            // 
            lblPre.Location = new Point(0, 0);
            lblPre.Name = "lblPre";
            lblPre.Size = new Size(100, 23);
            lblPre.TabIndex = 7;
            // 
            // lblStock
            // 
            lblStock.Location = new Point(0, 0);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(100, 23);
            lblStock.TabIndex = 9;
            // 
            // lblCat
            // 
            lblCat.Location = new Point(0, 0);
            lblCat.Name = "lblCat";
            lblCat.Size = new Size(100, 23);
            lblCat.TabIndex = 11;
            // 
            // FrmProductos
            // 
            ClientSize = new Size(282, 253);
            Controls.Add(gridProds);
            Controls.Add(panelForm);
            Name = "FrmProductos";
            ((System.ComponentModel.ISupportInitialize)gridProds).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        private void LoadData()
        {
            try { gridProds.DataSource = prodDL.GetAll(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            currentID = 0;
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtCategoria.Clear();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El código y nombre son requeridos.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio)) { MessageBox.Show("Precio inválido"); return; }
            if (!int.TryParse(txtStock.Text, out int stock)) { MessageBox.Show("Stock inválido"); return; }

            Producto p = new Producto
            {
                ID = currentID,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                Precio = precio,
                Stock = stock,
                Categoria = txtCategoria.Text
            };

            try
            {
                if (currentID == 0) prodDL.Insert(p);
                else prodDL.Update(p);
                
                BtnLimpiar_Click(sender, e);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (gridProds.SelectedRows.Count > 0)
            {
                currentID = Convert.ToInt32(gridProds.SelectedRows[0].Cells["ID"].Value);
                txtCodigo.Text = gridProds.SelectedRows[0].Cells["Codigo"].Value?.ToString();
                txtNombre.Text = gridProds.SelectedRows[0].Cells["Nombre"].Value?.ToString();
                txtDescripcion.Text = gridProds.SelectedRows[0].Cells["Descripcion"].Value?.ToString();
                txtPrecio.Text = gridProds.SelectedRows[0].Cells["Precio"].Value?.ToString();
                txtStock.Text = gridProds.SelectedRows[0].Cells["Stock"].Value?.ToString();
                txtCategoria.Text = gridProds.SelectedRows[0].Cells["Categoria"].Value?.ToString();
            }
            else { MessageBox.Show("Seleccione una fila para editar."); }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (gridProds.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(gridProds.SelectedRows[0].Cells["ID"].Value);
                        prodDL.Delete(id);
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
