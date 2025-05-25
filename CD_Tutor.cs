using CapaConexion;
using CapaEntidad;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatoss
{
    public class CD_Tutor
    {
        private ConexionSQL conexion = new ConexionSQL();
       
        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();
        public DataTable ObtenerTutores()
        {
            SqlConnection conn = conexion.AbrirConexion();
            string query = "SELECT * FROM Tutor";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conexion.CerrarConexion();
            return dt;
        }

        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "MostrarTutor";
            comando.CommandType = CommandType.StoredProcedure;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }
        public void InsertarTutor(string nombre, string apellido, string telefono, string correo)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = ("InsertarTutor");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Nombre", nombre);
            comando.Parameters.AddWithValue("@Apellido", apellido);
            comando.Parameters.AddWithValue("@Telefono", telefono);
            comando.Parameters.AddWithValue("@Correo", correo);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();


        }

        public void ActualizarTutor(int idTutor, string nombre, string apellido, string telefono, string correo)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText =  ("ActualizarTutor");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id_Tutor", idTutor);
            comando.Parameters.AddWithValue("@Nombre", nombre);
            comando.Parameters.AddWithValue("@Apellido", apellido);
            comando.Parameters.AddWithValue("@Telefono", telefono);
            comando.Parameters.AddWithValue("@Correo", correo);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();


        }

        public void EliminarTutor(int idTutor)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText =  ("EliminarTutor");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id_Tutor", idTutor);

            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }
        public void Buscar(int id)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "BuscarTutor";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Tutor", id);
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }
        public DataTable BuscarTutor(string nombre)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = ("BuscarTutor");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@NombreTutor", nombre);

            SqlDataAdapter da = new SqlDataAdapter(comando);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;


        }
    }
}
