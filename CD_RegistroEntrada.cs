using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaConexion;
using CapaEntidad;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;

namespace CapaDatoss
{
   public class CD_RegistroEntrada
    {
        private ConexionSQL conexion = new ConexionSQL();

        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();

        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "MostrarEntrada";
            comando.CommandType = CommandType.StoredProcedure;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }
        public void InsertarEntrada(int idProducto, int cantidad, int umbralMinimo, DateTime fechaEntrada)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText =  ("InsertarRegistroEntrada");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id_Producto", idProducto);
            comando.Parameters.AddWithValue("@Cantidad", cantidad);
            comando.Parameters.AddWithValue("@Umbral_Minimo", umbralMinimo);
            comando.Parameters.AddWithValue("@Fecha_Entrada", fechaEntrada);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();

        }

        public void ActualizarEntrada(int idRegistro, int idProducto, int cantidad, int umbralMinimo, DateTime fechaEntrada)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText =  ("ActualizarRegistroEntrada");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id_Registro", idRegistro);
            comando.Parameters.AddWithValue("@Id_Producto", idProducto);
            comando.Parameters.AddWithValue("@Cantidad", cantidad);
            comando.Parameters.AddWithValue("@Umbral_Minimo", umbralMinimo);
            comando.Parameters.AddWithValue("@Fecha_Entrada", fechaEntrada);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();

        }

        public void EliminarEntrada(int idRegistro)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText =  ("EliminarRegistroEntrada");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id_Registro", idRegistro);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();

        }
        public void Buscar(int id)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "BuscarRegistroEntrada";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Registro_Entrada", id);
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public DataTable BuscarPorNombre(string nombre)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = ("BuscarRegistroEntradaPorNombre");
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
            comando.CommandText = ("BuscarRegistroEntradaPorFecha");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Fecha_Entrada", fecha.Date);

            SqlDataAdapter da = new SqlDataAdapter(comando);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;

        }


    }
}
