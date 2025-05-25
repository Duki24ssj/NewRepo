using CapaDatoss;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CapaNegocio
{
    public class CN_Tutor
    {
        // Se declara el campo 
        private CD_Tutor objetoCD = new CD_Tutor();
        // Constructor donde se instancia el objeto de CD_Tutor
        public void InsertarTutor(string nombre, string apellido, string telefono, string correo)
        {
            objetoCD.InsertarTutor(nombre, apellido, telefono, correo);
        }

        public void EditarTutor(int idTutor, string nombre, string apellido, string telefono, string correo)
        {
            objetoCD.ActualizarTutor(idTutor, nombre, apellido, telefono, correo);
        }

        public void EliminarTutor(int idTutor)
        {
            objetoCD.EliminarTutor(idTutor);
        }

        public DataTable MostrarTutores()
        {
            DataTable tabla = new DataTable();
            tabla = objetoCD.Mostrar();
            return tabla;
        }
        public DataTable BuscarPorNombre(string nombre)
        {
            return objetoCD.BuscarTutor(nombre);
        }
    }
}
