using Microsoft.Data.SqlClient;
using System.Data;
using CapaDatoss;
using CapaConexion;
using CapaEntidad;
using CapaNegocio;

namespace Prototipo_Original
{
    public partial class Form1 : Form
    {
        private CN_Rol rolRepo = new CN_Rol();
        private CN_Usuario usuarioRepo = new CN_Usuario();


        public Form1()
        {
            InitializeComponent();
           
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataTable dt = rolRepo.ObtenerRoles();
            cmbRol.DataSource = dt;
            cmbRol.DisplayMember = "Nombre_Rol";
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string nombreUsuario = txtNombre.Text.Trim();
            string contraseña = txtContraseña.Text;
            string rol = cmbRol.Text;

            bool valido = usuarioRepo.ValidarUsuario(nombreUsuario,  contraseña, rol);

            if (valido)
            {
                MessageBox.Show("Inicio de sesión exitoso.");
                UsuarioActivo.Rol = rol;
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Datos incorrectos. Verifica tu nombre, apellido, contraseña y rol.");
            }

        }
    }
}
