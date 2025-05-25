using Microsoft.Data.SqlClient;

namespace CapaConexion
{
   
    public class ConexionSQL
    {
        private SqlConnection conexion = new SqlConnection(
             "Server=Toshiba\\SQLEXPRESS;Database=BaseDeDatos;Trusted_Connection=True;TrustServerCertificate=True;"
         );

        // Método para abrir la conexión
        public SqlConnection AbrirConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
            {
                conexion.Open();
            }
            return conexion;
        }

        // Método para cerrar la conexión
        public SqlConnection CerrarConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }
            return conexion;
        }
    }
}
