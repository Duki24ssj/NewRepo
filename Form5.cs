using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatoss;
using CapaEntidad;
using CapaNegocio;
using Microsoft.Data.SqlClient;

namespace Prototipo_Original
{
    public partial class Form5 : Form
    {
        private CD_Tutor Objeto = new CD_Tutor();
        private CN_Aula objetoCN = new CN_Aula();
        bool editar = false;
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            CargarTutores();
            MostrarDatos();
        }

        private void CargarTutores()
        {
            cmbTutores.DisplayMember = "Nombre";
            cmbTutores.ValueMember = "ID_Tutor";
            cmbTutores.DataSource = Objeto.ObtenerTutores();
        }

        private void MostrarDatos()
        {
            
        }

        private void LimpiarCampos()
        {
            
            txtNombreAula.Clear();
            cmbTutores.SelectedIndex = -1;
        }

        //Boton Guardar
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (editar == false)
            {
                try
                {
                    objetoCN.InsertarAula(txtNombreAula.Text,
                 Convert.ToInt32(cmbTutores.SelectedValue));
                    MessageBox.Show("Registro guardado correctamente", "Guardado");
                    MostrarDatos();


                    // Limpiar los campos llamando a un método que lo haga

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el registro: " + ex.Message, "Error");
                }
            }
            else
            {
                try
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_Aula"].Value);
                    objetoCN.EditarAula(id, txtNombreAula.Text,
                 Convert.ToInt32(cmbTutores.SelectedValue));
                    MessageBox.Show("Registro guardado correctamente", "Guardado");
                    MostrarDatos();


                    // Limpiar los campos llamando a un método que lo haga

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar el producto: " + ex.Message, "Error");
                }

                LimpiarCampos();
            }
        }

        //Boton Buscar
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
       
            string nombre = txtBuscarNombre.Text.Trim();
            DataTable resultado;

            if (!string.IsNullOrEmpty(nombre))
            {
                resultado = objetoCN.BuscarAula(nombre);
                dataGridView1.DataSource = resultado;

                if (resultado.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron registros con ese nombre.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un nombre para buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        //Boton Editar
        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                editar = true;
                txtNombreAula.Text = dataGridView1.CurrentRow.Cells["Nombre"].Value.ToString();
                cmbTutores.SelectedValue = dataGridView1.CurrentRow.Cells["ID_Tutor"].Value.ToString();
               
               

            }
            else
            {
                MessageBox.Show("Debe seleccionar un Producto");
            }

            MostrarDatos();
            LimpiarCampos();
        }

        //Boton Eliminar
        private void toolStripButton4_Click(object sender, EventArgs e)
        {

        }

        private void registroDeSalidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form3().Show(); this.Hide();
        }

        private void registrarMaestroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form4().Show(); this.Hide();
        }

        private void registrarAulaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form5().Show(); this.Hide();
        }

        private void registrarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (UsuarioActivo.Rol == "Administrador")
                new Form6().Show();
            else
                MessageBox.Show("Acceso restringido. Solo el administrador puede acceder.",
                                "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.Hide();
        }
    }
}
