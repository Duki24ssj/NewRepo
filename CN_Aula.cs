using CapaDatoss;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
   public class CN_Aula
    {
        private CD_Aula objetoCD = new CD_Aula();

        public DataTable Mostrar()
        {
            DataTable tabla = new DataTable();
            tabla = objetoCD.Mostrar();
            return tabla;
        }
        public void InsertarAula(string nombre, int tutor)
        {
            objetoCD.Insertar(nombre, tutor);
        }

        public void EditarAula(int id, string nombre, int tutor)
        {
            objetoCD.Actualizar(id, nombre, tutor);
        }

        public void EliminarAula(int id)
        {
            objetoCD.Eliminar(id);
        }

        public DataTable BuscarAula(string nombre)
        {
            return objetoCD.BuscarAula(nombre);
        }
    }
}
