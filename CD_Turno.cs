using CapaConexion;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatoss
{
    public class CD_Turno
    {
        private ConexionSQL conexion = new ConexionSQL();

        public DataTable ObtenerTurnos()
        {
            using (SqlConnection conn = conexion.AbrirConexion())
            {
                string query = "SELECT ID_Turno, Nombre_Turno FROM Turno";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
