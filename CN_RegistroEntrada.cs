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
    public class CN_RegistroEntrada
    {
         private CD_RegistroEntrada objetoCD = new CD_RegistroEntrada();


        public DataTable MostrarEntrada()
        {
            DataTable tabla = new DataTable();
            tabla = objetoCD.Mostrar();
            return tabla;
        }
        public void InsertarEntrada(int idProducto, int cantidad, int umbralMinimo, DateTime fechaEntrada)
        {
            objetoCD.InsertarEntrada(idProducto, cantidad, umbralMinimo, fechaEntrada);
        }

        public void EditarEntrada(int idRegistro, int idProducto, int cantidad, int umbralMinimo, DateTime fechaEntrada)
        {
            objetoCD.ActualizarEntrada(idRegistro, idProducto, cantidad, umbralMinimo, fechaEntrada);
        }

        public void EliminarEntrada(int idRegistro)
        {
            objetoCD.EliminarEntrada(idRegistro);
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
