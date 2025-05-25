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
using CapaNegocio;
using CapaEntidad;
using Microsoft.Data.SqlClient;

namespace Prototipo_Original
{
    public partial class Form6 : Form
    {

      
        private CN_Usuario objetoCN = new CN_Usuario();
        private CD_Rol rolRepo = new CD_Rol();
        bool editar = false;
        public Form6()
        {
            InitializeComponent();
         
        }

        private void Form6_Load(object sender, EventArgs e)
        {

            MostrarDatos();
            CargarRoles();
        }

        private void MostrarDatos()
        {
            CN_Usuario objeto = new CN_Usuario();
            dataGridView1.DataSource = objeto.Mostrar();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Definir colores del encabezado
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Chocolate;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            // Ocultar la columna ID
            dataGridView1.Columns[0].Visible = false;

            // Cambiar el texto de los encabezados
            dataGridView1.Columns[1].HeaderText = "Usuario";
            dataGridView1.Columns[2].HeaderText = "Contraseña";
            dataGridView1.Columns[3].HeaderText = "Rol";
           

        }
        private void CargarRoles()
        {
            comboRol.DisplayMember = "Nombre_Rol";
            comboRol.ValueMember = "ID_Rol";
            comboRol.DataSource = rolRepo.ObtenerRoles();
        }
       

       


        private void LimpiarCampos()
        {
            txtNombre.Clear();  
            txtContraseña.Clear();
          
        }

        //Boton Guardar
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (editar == false)
            {
                try
                {
                    objetoCN.InsertarUsuario (txtNombre.Text, txtContraseña.Text, Convert.ToInt32(comboRol.SelectedValue));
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
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_Registro_Salida"].Value);
                    objetoCN.EditarUsuario(id, txtNombre.Text, txtContraseña.Text, Convert.ToInt32(comboRol.SelectedValue)
                );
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
                resultado = objetoCN.BuscarUsuario(nombre);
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
     
        //Boton Eliminar
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_Usuario"].Value);
                objetoCN.EliminarUsuario(id);
                MessageBox.Show("Registro eliminado correctamente", "Eliminado");
                MostrarDatos();
            }
            else
            {
                MessageBox.Show("Seleccione un registro para eliminar", "Error");
            }
        }

        //Boton Editar
        private void toolStripButton5_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                editar = true;
                txtNombre.Text = dataGridView1.CurrentRow.Cells["Nombre"].Value.ToString();
                txtContraseña.Text = dataGridView1.CurrentRow.Cells["Apellido"].Value.ToString();
                comboRol.SelectedValue = dataGridView1.CurrentRow.Cells["ID_Rol"].Value.ToString();

            }
            else
            {
                MessageBox.Show("Debe seleccionar un Producto");
            }

            MostrarDatos();
            LimpiarCampos();
        }
      

        private void registrarMaestroToolStripMenuItem_Click(object sender, EventArgs e)
        {
        
            new Form2().Show();
            this.Hide();

        }

        private void registrarAulaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form4().Show();
            this.Hide();  
        }

        private void registrarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
           new Form5().Show();
            this.Hide(); 
        }

        private void registroDeSalidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
        new Form3().Show();
            this.Hide();  // Oculta el login
        }
    }
}

