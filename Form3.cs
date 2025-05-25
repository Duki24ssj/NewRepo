using CapaDatoss;
using CapaEntidad;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace Prototipo_Original
{
    public partial class Form3 : Form
    {
        // Instancia de la capa de negocio para manejar salidas
        private CN_Salida objetoCN = new CN_Salida();
        private CD_Turno turno = new CD_Turno();
        private CD_Aula aula = new CD_Aula();
        private CD_Tutor tutor = new CD_Tutor();
        private CD_Producto producto = new CD_Producto();
        bool editar = false;

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            MostrarDatos();

            CargarProductos();
            CargarTutores();
            CargarAulas();
            CargarTurnos();

        }
        private void CargarProductos()
        {
           
            cmbProducto.DataSource =producto.ObtenerProductos;
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "ID_Producto";
        }

        private void CargarTutores()
        {
           
            cmbTutor.DataSource = tutor.ObtenerTutores;
            cmbTutor.DisplayMember = "Nombre";
            cmbTutor.ValueMember = "ID_Tutor";
        }

        private void CargarAulas()
        {           
            cmbAula.DisplayMember = "Nombre";
            cmbAula.ValueMember = "ID_Aula";
            cmbAula.DataSource = aula.ObtenerAulas;
        }

        private void CargarTurnos()
        {
            cmbTurno.DisplayMember = "Nombre_Turno";
            cmbTurno.ValueMember = "ID_Turno";
            cmbTurno.DataSource = turno.ObtenerTurnos;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void registroDeEntradaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form2().Show(); this.Hide();
        }
        private void MostrarDatos()
        {
            CN_Salida objeto = new CN_Salida();
           dataGridView1.DataSource = objeto.MostrarSalida();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            // Definir colores del encabezado
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Chocolate;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            // Ocultar la columna ID
            dataGridView1.Columns[0].Visible = false;

            // Cambiar el texto de los encabezados
            dataGridView1.Columns[1].HeaderText = "Producto";
            dataGridView1.Columns[2].HeaderText = "Tutor";
            dataGridView1.Columns[3].HeaderText = "Aula";
            dataGridView1.Columns[4].HeaderText = "Turno";
            dataGridView1.Columns[5].HeaderText = "Cantidad";
            dataGridView1.Columns[6].HeaderText = "Fecha";
        }

        private void LimpiarCampos()
        {
          
            txtCantidad.Clear();
            
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            var rs = new RegistroSalida
            {
                ID_Producto = Convert.ToInt32(cmbProducto.SelectedValue),
                ID_Tutor = Convert.ToInt32(cmbTutor.SelectedValue),
                ID_Aula = Convert.ToInt32(cmbAula.SelectedValue),
                ID_Turno = Convert.ToInt32(cmbTurno.SelectedValue),
                Cantidad_Entregada = int.Parse(txtCantidad.Text),
                Fecha_Salida = dtpFecha.Value
            };
          
            MostrarDatos();
            LimpiarCampos();
        }

//Boton de buscar
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            string nombre = txtBuscarNombre.Text.Trim();
            DateTime fecha = dtpBuscarFecha.Value.Date;
            DataTable resultado;

            if (!string.IsNullOrEmpty(nombre))
            {
                resultado = objetoCN.BuscarPorNombre(nombre);
            }
            else
            {
                resultado = objetoCN.BuscarPorFecha(fecha);
            }

            dataGridView1.DataSource = resultado;

            if (resultado.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron registros con esos criterios.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        //Boton de Eliminar
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_Registro_Salida"].Value);
                objetoCN.EliminarSalida(id);
                MessageBox.Show("Registro eliminado correctamente", "Eliminado");
                MostrarDatos();
            }
            else
            {
                MessageBox.Show("Seleccione un registro para eliminar", "Error");
            }
         
        }

        //Boton de Guardar
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (editar == false)
            {
                try
                {
                    objetoCN.InsertarSalida(Convert.ToInt32(cmbProducto.SelectedValue),
                 Convert.ToInt32(cmbTutor.SelectedValue),
                Convert.ToInt32(cmbAula.SelectedValue),
               Convert.ToInt32(cmbTurno.SelectedValue),
                 int.Parse(txtCantidad.Text),
                dtpFecha.Value);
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
                    objetoCN.EditarSalida(id, Convert.ToInt32(cmbProducto.SelectedValue),
                 Convert.ToInt32(cmbTutor.SelectedValue),
                Convert.ToInt32(cmbAula.SelectedValue),
               Convert.ToInt32(cmbTurno.SelectedValue),
                 int.Parse(txtCantidad.Text),
                dtpFecha.Value);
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

        private void registrarMaestroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form4().Show(); this.Hide();
        }

        private void registrarAulaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form5().Show(); this.Hide();
        }

        private void registrarUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (UsuarioActivo.Rol == "Administrador")
                new Form6().Show();
            else
                MessageBox.Show("Acceso restringido. Solo el administrador puede acceder.",
                                "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.Hide();

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        //Boton de Editar
        private void toolStripButton5_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                editar = true;
                cmbProducto.SelectedValue = dataGridView1.CurrentRow.Cells["ID_Producto"].Value.ToString();
                cmbTutor.SelectedValue = dataGridView1.CurrentRow.Cells["ID_Tutor"].Value.ToString();
                cmbAula.SelectedValue = dataGridView1.CurrentRow.Cells["ID_Aula"].Value.ToString();
                cmbTurno.SelectedValue = dataGridView1.CurrentRow.Cells["ID_Turno"].Value.ToString();
                txtCantidad.Text = dataGridView1.CurrentRow.Cells["Cantidad_Entregada"].Value.ToString();
                dtpFecha.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Fecha_Salida"].Value);
            }
            else
            {
                MessageBox.Show("Debe seleccionar un Producto");
            }

            MostrarDatos();
            LimpiarCampos();
        }

        private void crearNuevoRegistroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var rs = new RegistroSalida
            {
               
                ID_Producto = Convert.ToInt32(cmbProducto.SelectedValue),
                ID_Tutor = Convert.ToInt32(cmbTutor.SelectedValue),
                ID_Aula = Convert.ToInt32(cmbAula.SelectedValue),
                Cantidad_Entregada = int.Parse(txtCantidad.Text),
                Fecha_Salida = dtpFecha.Value
            };
           
            MostrarDatos();
            LimpiarCampos();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbTutor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
