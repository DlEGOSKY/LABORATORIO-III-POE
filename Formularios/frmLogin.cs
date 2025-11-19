using System;
using System.Drawing;
using System.Windows.Forms;
using InventarioPOE.Repositorios;

namespace InventarioPOE.Formularios
{
    public class frmLogin : Form
    {
        private Label lblUsuario;
        private Label lblContrasena;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnIniciarSesion;

        private readonly AuthRepository _auth;

        public frmLogin()
        {
            _auth = new AuthRepository();
            InicializarFormulario();
            CrearControles();
        }

        private void InicializarFormulario()
        {
            this.Text = "Inicio de Sesión";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(400, 250);
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
        }

        private void CrearControles()
        {
            lblUsuario = new Label()
            {
                Text = "Usuario:",
                Location = new Point(40, 40),
                AutoSize = true
            };

            txtUsuario = new TextBox()
            {
                Name = "txtUsuario",
                Location = new Point(150, 35),
                Width = 180
            };

            lblContrasena = new Label()
            {
                Text = "Contraseña:",
                Location = new Point(40, 85),
                AutoSize = true
            };

            txtContrasena = new TextBox()
            {
                Name = "txtContrasena",
                Location = new Point(150, 80),
                Width = 180,
                UseSystemPasswordChar = true
            };

            btnIniciarSesion = new Button()
            {
                Name = "btnIniciarSesion",
                Text = "Ingresar",
                Location = new Point(150, 130),
                Width = 120,
                Height = 30
            };
            btnIniciarSesion.Click += BtnIniciarSesion_Click;

            this.Controls.AddRange(new Control[]
            {
                lblUsuario, txtUsuario,
                lblContrasena, txtContrasena,
                btnIniciarSesion
            });
        }

       
        private void BtnIniciarSesion_Click(object sender, EventArgs e)
        {

            var user = txtUsuario.Text.Trim();

            var pass = txtContrasena.Text.Trim();



            if (string.IsNullOrWhiteSpace(user) ||

                string.IsNullOrWhiteSpace(pass))

            {

                MessageBox.Show("Ingrese usuario y contraseña.");

                return;

            }



            bool ok;



            try

            {

                ok = _auth.Login(user, pass);

            }

            catch (Exception ex)

            {

                MessageBox.Show("Error al validar: " + ex.Message);

                return;

            }



            if (!ok)

            {

                MessageBox.Show("Usuario o contraseña incorrectos.");

                txtContrasena.Clear();

                txtContrasena.Focus();

                return;

            }




            this.Hide();

            using (var frm = new frmRegistrarProducto())

            {

                frm.ShowDialog();

            }

            this.Close();

        }
    }
}
