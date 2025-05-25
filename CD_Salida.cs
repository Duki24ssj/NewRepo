using CapaConexion;
using CapaEntidad;
using Microsoft.Data.SqlClient;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatoss
{
   public class CD_Salida
    {
        private ConexionSQL conexion = new ConexionSQL();
        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();       
        

        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "MostrarSalida";
            comando.CommandType = CommandType.StoredProcedure;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }

        public void Insertar(int idProducto, int idTutor, int idAula, int idTurno, int cantidadEntregada, DateTime fechaSalida)
        {
            
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "InsertarRegistroSalida";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Producto", idProducto);
            comando.Parameters.AddWithValue("@ID_Tutor", idTutor);
            comando.Parameters.AddWithValue("@ID_Aula", idAula);
            comando .Parameters.AddWithValue("@ID_Turno", idTurno);
            comando.Parameters.AddWithValue("@Cantidad_Entregada", cantidadEntregada);
            comando.Parameters.AddWithValue("@Fecha_Salida", fechaSalida);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();

        }

        public void Editar (int idRegistroSalida, int idProducto, int idTutor, int idAula, int idTurno, int cantidadEntregada, DateTime fechaSalida)
        {
          
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "ActualizarRegistroSalida";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Registro_Salida", idRegistroSalida);
            comando.Parameters.AddWithValue("@ID_Producto", idProducto);
            comando.Parameters.AddWithValue("@ID_Tutor", idTutor);
            comando.Parameters.AddWithValue("@ID_Aula", idAula);
            comando.Parameters.AddWithValue("@ID_Turno", idTurno);
            comando.Parameters.AddWithValue("@Cantidad_Entregada", cantidadEntregada);
            comando.Parameters.AddWithValue("@Fecha_Salida", fechaSalida);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public void Eliminar(int id)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "EliminarRegistroSalida";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Registro_Salida", id);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public void Buscar(int id )
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "BuscarRegistroSalida";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Registro_Salida", id);
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public DataTable BuscarPorNombre(string nombre)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = ("BuscarRegistroSalidaPorNombre");
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@NombreProducto", nombre);

                SqlDataAdapter da = new SqlDataAdapter(comando);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
          
           
        }

        public DataTable BuscarPorFecha(DateTime fecha)
        {
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = ("BuscarRegistroSalidaPorFecha");
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@Fecha_Salida", fecha.Date);

                SqlDataAdapter da = new SqlDataAdapter(comando);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
          
        }
    }
}