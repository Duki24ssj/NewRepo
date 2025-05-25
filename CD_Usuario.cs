using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using CapaConexion;
using CapaEntidad;

namespace CapaDatoss
{
    // Clase que gestiona todas las operaciones relacionadas con los usuarios en la base de datos
    public class CD_Usuario
    {
        // Instancia de la clase de conexión a base de datos
        private ConexionSQL conexion = new ConexionSQL(); // crear el objeto de conexión

        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();

        // Uso de SELECT
        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "MostrarUsuario";
            comando.CommandType = CommandType.StoredProcedure;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }
        public void Insertar(string nombre, string contraseña, int rol)
        {

            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = ("InsertarUsuario");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Nombre_Usuario", nombre);
            comando.Parameters.AddWithValue("@Contraseña", contraseña);
            comando.Parameters.AddWithValue("@ID_Rol", rol);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public void Actualizar(int id, string nombre, string contraseña, int rol)
        {
            SqlConnection con = conexion.AbrirConexion();
            SqlCommand cmd = new SqlCommand("ActualizarUsuario", con);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Usuario", id);
            comando.Parameters.AddWithValue("@Nombre_Usuario", nombre);
            comando.Parameters.AddWithValue("@Contraseña", contraseña);
            comando.Parameters.AddWithValue("@ID_Rol", rol);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public void Eliminar(int id)
        {
            SqlConnection con = conexion.AbrirConexion();
            SqlCommand cmd = new SqlCommand("EliminarUsuario", con);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@ID_Usuario", id);
            comando.ExecuteNonQuery();
            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public DataTable Buscar(int id)
        {
            SqlCommand cmd = new SqlCommand("BuscarUsuario");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_Usuario", id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            da.Fill(tabla);
            return tabla;
        }

        public DataTable BuscarUsuario(string nombre)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = ("BuscarUsuario");
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@NombreUsuario", nombre);

            SqlDataAdapter da = new SqlDataAdapter(comando);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;


        }
    }
}
