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
    public class CD_Producto
    {
        private ConexionSQL conexion = new ConexionSQL();

        public DataTable ObtenerProductos()
        {
            SqlConnection conn = conexion.AbrirConexion();
            string query = "SELECT * FROM Producto";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conexion.CerrarConexion();
            return dt;
        }

        public Producto ObtenerProductoPorId(int id)
        {
            SqlConnection conn = conexion.AbrirConexion();
            string query = "SELECT * FROM Producto WHERE ID_Producto = @ID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", id);
            SqlDataReader reader = cmd.ExecuteReader();
            Producto producto = null;

            if (reader.Read())
            {
                producto = new Producto
                {
                    ID_Producto = reader.GetInt32(reader.GetOrdinal("ID_Producto")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Categoria = reader.GetString(reader.GetOrdinal("Categoria")),
                    Cantidad_Disponible = reader.GetInt32(reader.GetOrdinal("Cantidad_Disponible")),
                    Umbral_Minimo = reader.GetInt32(reader.GetOrdinal("Umbral_Minimo")),
                    Fecha_Ingreso = reader.GetDateTime(reader.GetOrdinal("Fecha_Ingreso"))
                };
            }

            reader.Close();
            conexion.CerrarConexion();
            return producto;
        }

        public void CrearProducto(Producto producto)
        {
            SqlConnection conn = conexion.AbrirConexion();
            string query = @"INSERT INTO Producto (ID_Producto, Nombre, Categoria, Cantidad_Disponible, Umbral_Minimo, Fecha_Ingreso)
                             VALUES (@ID, @Nombre, @Categoria, @Cantidad, @Umbral, @FechaIngreso)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", producto.ID_Producto);
            cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
            cmd.Parameters.AddWithValue("@Categoria", producto.Categoria);
            cmd.Parameters.AddWithValue("@Cantidad", producto.Cantidad_Disponible);
            cmd.Parameters.AddWithValue("@Umbral", producto.Umbral_Minimo);
            cmd.Parameters.AddWithValue("@FechaIngreso", producto.Fecha_Ingreso);
            cmd.ExecuteNonQuery();
            conexion.CerrarConexion();
        }

        public void ActualizarProducto(Producto producto)
        {
            SqlConnection conn = conexion.AbrirConexion();
            string query = @"UPDATE Producto
                             SET Nombre=@Nombre, Categoria=@Categoria, Cantidad_Disponible=@Cantidad, Umbral_Minimo=@Umbral, Fecha_Ingreso=@FechaIngreso
                             WHERE ID_Producto=@ID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", producto.ID_Producto);
            cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
            cmd.Parameters.AddWithValue("@Categoria", producto.Categoria);
            cmd.Parameters.AddWithValue("@Cantidad", producto.Cantidad_Disponible);
            cmd.Parameters.AddWithValue("@Umbral", producto.Umbral_Minimo);
            cmd.Parameters.AddWithValue("@FechaIngreso", producto.Fecha_Ingreso);
            cmd.ExecuteNonQuery();
            conexion.CerrarConexion();
        }

        public void EliminarProducto(int id)
        {
            SqlConnection conn = conexion.AbrirConexion();
            string query = "DELETE FROM Producto WHERE ID_Producto=@ID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", id);
            cmd.ExecuteNonQuery();
            conexion.CerrarConexion();
        }
    }
}
