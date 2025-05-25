
using System.Data;
using Microsoft.Data.SqlClient;
using CapaConexion;
using CapaDatoss;

namespace CapaDatoss
{
    public class CD_Rol
    {
        private ConexionSQL conexion = new ConexionSQL();

        public DataTable ObtenerRoles()
        {
            using (SqlConnection conn = conexion.AbrirConexion())
            {
                string query = "SELECT ID_Rol, Nombre_Rol FROM Rol";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


    }



}

