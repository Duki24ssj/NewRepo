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
    public class CD_Aula
    {
        private ConexionSQL conexion = new ConexionSQL(); // crear el objeto de conexión
        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();

        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "MostrarAula";
            comando.CommandType = CommandType.StoredProcedure;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }
        public DataTable ObtenerAulas()
        {
            SqlConnection conn = conexion.AbrirConexion(); // abrir conexión
            string query = @"SELECT A.ID_Aula, A.Nombre, T.Nombre AS Tutor 
                             FROM Aula A
                             JOIN Tutor T ON A.ID_Tutor = T.ID_Tutor";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conexion.CerrarConexion(); // cerrar conexión
            return dt;
        }
        public void Insertar(string nombre,  int tutor)
        {

            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = ("InsertarAula");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Nombre", nombre);
            comando.Parameters.AddWithValue("@ID_Tutor", tutor);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }
        public void Actualizar(int id, string nombre, int tutor)
        {
            SqlConnection con = conexion.AbrirConexion();
            SqlCommand cmd = new SqlCommand("ActualizarAula", con);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Aula", id);
            comando.Parameters.AddWithValue("@Nombre", nombre);
            comando.Parameters.AddWithValue("@ID_Tutor", tutor);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }
        public void Eliminar(int id)
        {
            SqlConnection con = conexion.AbrirConexion();
            SqlCommand cmd = new SqlCommand("EliminarAula", con);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Aula", id);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }
        public DataTable Buscar(int id)
        {
            SqlCommand cmd = new SqlCommand("BuscarAula");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_Aula", id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            da.Fill(tabla);
            return tabla;
        }

        public DataTable BuscarAula(string nombre)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = ("BuscarAula");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@NombreAula", nombre);

            SqlDataAdapter da = new SqlDataAdapter(comando);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;


        }


    }
}
