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
    public partial class Form2 : Form
    {
        // Instancia la clase CN_Producto para acceder a los métodos relacionados con productos
        private CN_Producto productoRepo = new CN_Producto();
        private CN_RegistroEntrada objetoCN = new CN_RegistroEntrada();
        bool editar = false;
        public Form2()
        {
            InitializeComponent();

        }


        private void guaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFecha_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            CargarProductos();
            MostrarDatos();
           
        }

        private void archivoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Form2_Load_1(object sender, EventArgs e)
        {
            CargarProductos();
            MostrarDatos();
           

        }

        // Metodo para mostrar datos
        private void CargarProductos()
        {
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "ID_Producto";
            cmbProducto.DataSource = productoRepo.ObtenerProductos();
        }

        private void MostrarDatos()
        {
            CN_RegistroEntrada objeto = new CN_RegistroEntrada();
            dataGridView1.DataSource = objeto.MostrarEntrada();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            // Definir colores del encabezado
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Chocolate;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            // Ocultar la columna ID
            dataGridView1.Columns[0].Visible = false;

            // Cambiar el texto de los encabezados
            dataGridView1.Columns[1].HeaderText = "Producto";
            dataGridView1.Columns[2].HeaderText = "Cantidad";
            dataGridView1.Columns[3].HeaderText = "Umbral Minimo";
            dataGridView1.Columns[4].HeaderText = "Fecha";
            
        }

        private void LimpiarCampos()
        {
            
            txtCantidad.Clear();
            txtUmbral.Clear();
           
        }

        // Botón Buscar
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

        


        // Botón Eliminar
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_Registro_Entrada"].Value);
                objetoCN.EliminarEntrada(id);
                MessageBox.Show("Registro eliminado correctamente", "Eliminado");
                MostrarDatos();
            }
            else
            {
                MessageBox.Show("Seleccione un registro para eliminar", "Error");
            }

        }

        // Botón Editar
        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                editar = true;
                cmbProducto.SelectedValue = dataGridView1.CurrentRow.Cells["ID_Producto"].Value.ToString();
                txtCantidad.Text = dataGridView1.CurrentRow.Cells["Cantidad_Entregada"].Value.ToString();
                txtUmbral.Text = dataGridView1.CurrentRow.Cells["Cantidad_Entregada"].Value.ToString();
                dtpFecha.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Fecha_Salida"].Value);
            }
            else
            {
                MessageBox.Show("Debe seleccionar un Producto");
            }

            MostrarDatos();
            LimpiarCampos();
        }

        // Botón Guardar
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (editar == false)
            {
                try
                {
                    objetoCN.InsertarEntrada(Convert.ToInt32(cmbProducto.SelectedValue),
                 int.Parse(txtCantidad.Text), int.Parse(txtUmbral.Text),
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
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID_Registro_Entrada"].Value);
                    objetoCN.EditarEntrada(id, Convert.ToInt32(cmbProducto.SelectedValue),
                 int.Parse(txtCantidad.Text), int.Parse(txtUmbral.Text),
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



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void archivoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void registroDeSalidaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Form3().Show(); this.Hide();
        }

        private void dtpFecha_TextChanged(object sender, EventArgs e)
        {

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
            // Verifica si el usuario activo tiene el rol de 'Administrador'.
            // Si es así, abre el Form6 (menú del administrador).
            // Si no, muestra un mensaje de advertencia indicando que el acceso está restringido.

            if (UsuarioActivo.Rol == "Administrador")
                new Form6().Show();
            else
                MessageBox.Show("Acceso restringido. Solo el administrador puede acceder.",
                                "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                cmbProducto.SelectedValue = row.Cells["ID_Producto"].Value;
                txtCantidad.Text = row.Cells["Cantidad_Disponible"].Value.ToString();
                txtUmbral.Text = row.Cells["Umbral_Minimo"].Value.ToString();
                dtpFecha.Value = Convert.ToDateTime(row.Cells["Fecha_Ingreso"].Value);
            }
        }

        private void chkFiltrarFecha_CheckedChanged(object sender, EventArgs e)
        {

        }
    }

}
