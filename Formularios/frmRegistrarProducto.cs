using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using InventarioPOE.Clases;
using InventarioPOE.Repositorios;
using InventarioPOE.UoW;

namespace InventarioPOE.Formularios
{
    public partial class frmRegistrarProducto : Form
    {
        private UnitOfWork _uow;
        private IProductoRepository _repo;

        public frmRegistrarProducto()
        {
            InitializeComponent();

            // Inicializamos UoW y repositorio
            _uow = new UnitOfWork();
            _repo = new ProductoRepository(_uow);

            // Eventos del formulario y controles
            this.Load += frmRegistrarProducto_Load;
            btnAgregar.Click += btnAgregar_Click;
            dgvRegistro.CellDoubleClick += dgvRegistro_CellDoubleClick;

            // Mayúsculas en textos
            txtNombre.CharacterCasing = CharacterCasing.Upper;
            txtCodigo.CharacterCasing = CharacterCasing.Upper;
            txtCategoria.CharacterCasing = CharacterCasing.Upper;

            // Validaciones de números
            txtPrecioUnitario.KeyPress += SoloDecimal_KeyPress;
            txtCantidad.KeyPress += SoloEntero_KeyPress;
            txtStockMinimo.KeyPress += SoloEntero_KeyPress;
        }

        // ======================
        // EVENTO LOAD DEL FORM
        // ======================
        private void frmRegistrarProducto_Load(object sender, EventArgs e)
        {
            Limpiar();
            CargarGrid();
        }

        // ======================
        // BOTÓN AGREGAR
        // ======================
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!CamposOk())
            {
                MessageBox.Show("Complete todos los campos correctamente.");
                return;
            }

            var codigo = txtCodigo.Text.Trim().ToUpper();

            // Validar que no exista código duplicado
            if (_repo.GetByCodigo(codigo) != null)
            {
                MessageBox.Show("El código ya existe, ingrese otro.");
                return;
            }

            // Parseos
            decimal precio = decimal.Parse(txtPrecioUnitario.Text, CultureInfo.InvariantCulture);
            int cantidad = int.Parse(txtCantidad.Text);
            int stockMin = int.Parse(txtStockMinimo.Text);

            var entidad = new Producto
            {
                Codigo = codigo,
                Nombre = txtNombre.Text.Trim().ToUpper(),
                Categoria = txtCategoria.Text.Trim().ToUpper(),
                PrecioUnitario = precio,
                Cantidad = cantidad,
                StockMinimo = stockMin,
                FechaRegistro = DateTime.Now
            };

            try
            {
                _uow.Begin();
                _repo.Add(entidad);
                _uow.Commit();

                CargarGrid();
                Limpiar();

                MessageBox.Show("Producto registrado correctamente.");
            }
            catch (Exception ex)
            {
                _uow.Rollback();
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // ======================
        // DOBLE CLICK EN GRID
        // ======================
        private void dgvRegistro_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Tomamos el IdProducto de la fila
            int id = (int)dgvRegistro.Rows[e.RowIndex].Cells["IdProducto"].Value;

            using (var frm = new frmRegistrarProductoCmd(id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarGrid();
                }
            }
        }

        // ======================
        // CARGAR GRID
        // ======================
        private void CargarGrid()
        {
            var lista = _repo
                .GetAll()
                .OrderByDescending(x => x.IdProducto)
                .ToList();

            dgvRegistro.DataSource = lista;

            // Opcional: ajustar columnas
            dgvRegistro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistro.ReadOnly = true;
            dgvRegistro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistro.MultiSelect = false;
            dgvRegistro.AllowUserToAddRows = false;

            // BONUS: pintar filas donde Cantidad < StockMinimo
            PintarFilasConStockBajo();
        }

        // BONUS EXTRA: cambio de color cuando Cantidad < StockMinimo
        private void PintarFilasConStockBajo()
        {
            foreach (DataGridViewRow row in dgvRegistro.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Cantidad"].Value == null ||
                    row.Cells["StockMinimo"].Value == null)
                    continue;

                int cant = Convert.ToInt32(row.Cells["Cantidad"].Value);
                int stockMin = Convert.ToInt32(row.Cells["StockMinimo"].Value);

                if (cant < stockMin)
                {
                    // Rojo suave para resaltar
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else
                {
                    // Normal
                    row.DefaultCellStyle.BackColor = dgvRegistro.DefaultCellStyle.BackColor;
                    row.DefaultCellStyle.ForeColor = dgvRegistro.DefaultCellStyle.ForeColor;
                }
            }
        }

        // ======================
        // LIMPIAR CONTROLES
        // ======================
        private void Limpiar()
        {
            txtNombre.Clear();
            txtCodigo.Clear();
            txtCategoria.Clear();
            txtPrecioUnitario.Clear();
            txtCantidad.Clear();
            txtStockMinimo.Clear();

            txtNombre.Focus();
        }

        // ======================
        // VALIDAR CAMPOS
        // ======================
        private bool CamposOk()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) return false;
            if (string.IsNullOrWhiteSpace(txtCodigo.Text)) return false;
            if (string.IsNullOrWhiteSpace(txtCategoria.Text)) return false;
            if (string.IsNullOrWhiteSpace(txtPrecioUnitario.Text)) return false;
            if (string.IsNullOrWhiteSpace(txtCantidad.Text)) return false;
            if (string.IsNullOrWhiteSpace(txtStockMinimo.Text)) return false;

            if (!decimal.TryParse(txtPrecioUnitario.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var precio) || precio < 0)
                return false;

            if (!int.TryParse(txtCantidad.Text, out var cant) || cant < 0)
                return false;

            if (!int.TryParse(txtStockMinimo.Text, out var stockMin) || stockMin < 0)
                return false;

            return true;
        }

       
        private void SoloDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;

            var txt = sender as TextBox;

            
            if (e.KeyChar == '.' && txt != null && !txt.Text.Contains('.')) return;

            e.Handled = true;
        }

        private void SoloEntero_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;

            e.Handled = true;
        }
    }
}
