using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using InventarioPOE.Clases;
using InventarioPOE.Repositorios;
using InventarioPOE.UoW;

namespace InventarioPOE.Formularios
{
    public class frmRegistrarProductoCmd : Form
    {
        private readonly int _idProducto;
        private readonly UnitOfWork _uow;
        private readonly IProductoRepository _repo;
        private Producto _entidad;

        private Label lblNombre, lblCodigo, lblCategoria, lblPrecio, lblCantidad, lblStockMinimo;
        private TextBox txtNombre, txtCodigo, txtCategoria, txtPrecioUnitario, txtCantidad, txtStockMinimo;
        private Button btnGuardar;

        public frmRegistrarProductoCmd(int idProducto)
        {
            _idProducto = idProducto;
            _uow = new UnitOfWork();
            _repo = new ProductoRepository(_uow);

            InicializarComponentes();
            this.Load += frmRegistrarProductoCmd_Load;
        }

        private void InicializarComponentes()
        {
            this.Text = "Editar Producto";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(480, 380);

            int xLabel = 30;
            int xText = 160;
            int y = 30;
            int sep = 35;

            lblNombre = new Label { Text = "Nombre:", Location = new Point(xLabel, y), AutoSize = true };
            txtNombre = new TextBox { Location = new Point(xText, y - 3), Width = 250 };
            y += sep;

            lblCodigo = new Label { Text = "Código:", Location = new Point(xLabel, y), AutoSize = true };
            txtCodigo = new TextBox { Location = new Point(xText, y - 3), Width = 150 };
            y += sep;

            lblCategoria = new Label { Text = "Categoría:", Location = new Point(xLabel, y), AutoSize = true };
            txtCategoria = new TextBox { Location = new Point(xText, y - 3), Width = 150 };
            y += sep;

            lblPrecio = new Label { Text = "Precio Unitario:", Location = new Point(xLabel, y), AutoSize = true };
            txtPrecioUnitario = new TextBox { Location = new Point(xText, y - 3), Width = 100 };
            y += sep;

            lblCantidad = new Label { Text = "Cantidad:", Location = new Point(xLabel, y), AutoSize = true };
            txtCantidad = new TextBox { Location = new Point(xText, y - 3), Width = 100 };
            y += sep;

            lblStockMinimo = new Label { Text = "Stock Mínimo:", Location = new Point(xLabel, y), AutoSize = true };
            txtStockMinimo = new TextBox { Location = new Point(xText, y - 3), Width = 100 };

            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(160, 280),
                Size = new Size(120, 35)
            };
            btnGuardar.Click += btnGuardar_Click;

            txtPrecioUnitario.KeyPress += SoloDecimal_KeyPress;
            txtCantidad.KeyPress += SoloEntero_KeyPress;
            txtStockMinimo.KeyPress += SoloEntero_KeyPress;

            txtNombre.CharacterCasing = CharacterCasing.Upper;
            txtCodigo.CharacterCasing = CharacterCasing.Upper;
            txtCategoria.CharacterCasing = CharacterCasing.Upper;

            this.Controls.AddRange(new Control[]
            {
                lblNombre, txtNombre,
                lblCodigo, txtCodigo,
                lblCategoria, txtCategoria,
                lblPrecio, txtPrecioUnitario,
                lblCantidad, txtCantidad,
                lblStockMinimo, txtStockMinimo,
                btnGuardar
            });
        }

        private void frmRegistrarProductoCmd_Load(object sender, EventArgs e)
        {
            _entidad = _repo.GetById(_idProducto);
            if (_entidad == null)
            {
                MessageBox.Show("No se encontró el producto.");
                this.DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtNombre.Text = _entidad.Nombre;
            txtCodigo.Text = _entidad.Codigo;
            txtCategoria.Text = _entidad.Categoria;
            txtPrecioUnitario.Text = _entidad.PrecioUnitario.ToString("0.##", CultureInfo.InvariantCulture);
            txtCantidad.Text = _entidad.Cantidad.ToString();
            txtStockMinimo.Text = _entidad.StockMinimo.ToString();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!CamposOk())
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            decimal precio = decimal.Parse(txtPrecioUnitario.Text, CultureInfo.InvariantCulture);
            int cantidad = int.Parse(txtCantidad.Text);
            int stockMinimo = int.Parse(txtStockMinimo.Text);

            _entidad.Nombre = txtNombre.Text.Trim().ToUpper();
            _entidad.Codigo = txtCodigo.Text.Trim().ToUpper();
            _entidad.Categoria = txtCategoria.Text.Trim().ToUpper();
            _entidad.PrecioUnitario = precio;
            _entidad.Cantidad = cantidad;
            _entidad.StockMinimo = stockMinimo;

            try
            {
                _uow.Begin();
                bool ok = _repo.Update(_entidad);
                _uow.Commit();

                if (!ok)
                {
                    throw new Exception("No se pudo actualizar el registro.");
                }

                MessageBox.Show("Producto actualizado correctamente.");
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                _uow.Rollback();
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private bool CamposOk()
        {
            return
                !string.IsNullOrWhiteSpace(txtNombre.Text) &&
                !string.IsNullOrWhiteSpace(txtCodigo.Text) &&
                !string.IsNullOrWhiteSpace(txtCategoria.Text) &&
                !string.IsNullOrWhiteSpace(txtPrecioUnitario.Text) &&
                !string.IsNullOrWhiteSpace(txtCantidad.Text) &&
                !string.IsNullOrWhiteSpace(txtStockMinimo.Text);
        }

        private void SoloDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;

            TextBox txt = sender as TextBox;
            if (e.KeyChar == '.' && txt != null && !txt.Text.Contains("."))
                return;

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
