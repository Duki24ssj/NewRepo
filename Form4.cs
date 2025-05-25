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
using Microsoft.Data.SqlClient;
using CapaNegocio;

namespace Prototipo_Original
{
    public partial class Form4 : Form
    {
        private CN_Tutor objetoCN = new CN_Tutor();
        bool editar = false;
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            MostrarDatos();
        }
        private void MostrarDatos()
        {
            CN_Tutor objeto = new CN_Tutor();
            dataGridView1.DataSource = objeto.MostrarTutores();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            // Definir colores del encabezado
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Chocolate;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            // Ocultar la columna ID
            dataGridView1.Columns[0].Visible = false;

            // Cambiar el texto de los encabezados
            dataGridView1.Columns[1].HeaderText = "Nombre";
            dataGridView1.Columns[2].HeaderText = "Apellido";
            dataGridView1.Columns[3].HeaderText = "Telfono";
            dataGridView1.Columns[4].HeaderText = "Correo";
          
        }

        private void LimpiarCampos()
        {
           
            txtNombre.Clear();
            txtTelefono.Clear();
            txtApellido.Clear();
            txtCorreo.Clear();
        }
        //Boton Guardar
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (editar == false)
            {
                try
                {
                    objetoCN.InsertarTutor(txtNombre.Text, txtApellido.Text, txtTelefono.Text, txtCorreo.Text);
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
                        int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_Tutor"].Value);
                        objetoCN.EditarTutor(id, txtNombre.Text, txtApellido.Text, txtTelefono.Text, txtCorreo.Text);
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
                resultado = objetoCN.BuscarPorNombre(nombre);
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
                txtNombre.Text = dataGridView1.CurrentRow.Cells["Nombre"].Value.ToString();
               txtApellido.Text = dataGridView1.CurrentRow.Cells["Apellido"].Value.ToString();
                txtTelefono.Text = dataGridView1.CurrentRow.Cells["Telefono"].Value.ToString();
               txtCorreo.Text = dataGridView1.CurrentRow.Cells["Correo"].Value.ToString();
               
            }
            else
            {
                MessageBox.Show("Debe seleccionar un Producto");
            }

            MostrarDatos();
            LimpiarCampos();
        }


        //Bonton Eliminar 
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_Tutor"].Value.ToString());
                objetoCN.EliminarTutor(id);
                MessageBox.Show("Registro eliminado correctamente", "Eliminado");
                MostrarDatos();
            }
            else
            {
                MessageBox.Show("Seleccione un registro para eliminar", "Error");
            }
        }

        private void registrarMaestroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form4().Show(); this.Hide();
        }

        private void registroDeSalidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form3().Show(); this.Hide();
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
