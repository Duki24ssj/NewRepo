using CapaDatoss;
using System.Data;
using CapaEntidad;
using System.Windows.Forms;

namespace CapaNegocio
{
    public class CN_Usuario
    {
        // Se declara el campo sin readonly
        private CD_Usuario objetocd = new CD_Usuario();

        public DataTable Mostrar()
        {
            DataTable tabla = new DataTable();
            tabla = objetocd.Mostrar();
            return tabla;
        }
        public void InsertarUsuario(string nombre, string contraseña, int rol)
        {
            objetocd.Insertar(nombre, contraseña, rol);
        }

        public void EditarUsuario(int id, string nombre, string contraseña, int rol)
        {
            objetocd.Actualizar(id, nombre, contraseña, rol);
        }

        public void EliminarUsuario(int id)
        {
            objetocd.Eliminar(id);
        }

        public DataTable BuscarUsuario(string nombre)
        {
            return objetocd.BuscarUsuario(nombre);
        }
    }
}
