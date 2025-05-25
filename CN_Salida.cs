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
    public class CN_Salida
    {
        private CD_Salida objetoCD = new CD_Salida();



        public DataTable MostrarSalida()
        {
            DataTable tabla = new DataTable();
            tabla = objetoCD.Mostrar();
            return tabla;
        }

        public void InsertarSalida(int idProducto, int idTutor, int idAula, int idTurno, int cantidadEntregada, DateTime fechaSalida)
        {
            objetoCD.Insertar( idProducto, idTutor,  idAula,  idTurno,  cantidadEntregada,  fechaSalida);
        }

        public void EliminarSalida(int idProducto)
        {
            objetoCD.Eliminar(idProducto);
        }

        public void EditarSalida(int idRegistroSalida, int idProducto, int idTutor, int idAula, int idTurno, int cantidadEntregada, DateTime fechaSalida)
        {
            objetoCD.Editar(idRegistroSalida, idProducto, idTutor, idAula, idTurno, cantidadEntregada, fechaSalida);
        }


        public DataTable BuscarPorNombre(string nombre)
        {
            return objetoCD.BuscarPorNombre(nombre);
        }

        public DataTable BuscarPorFecha(DateTime fecha)
        {
            return objetoCD.BuscarPorFecha(fecha);
        }
    }
}
