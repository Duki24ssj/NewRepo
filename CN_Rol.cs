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
    public class CN_Rol
    {
        private CD_Rol _cdRol;

        public CN_Rol()
        {
            _cdRol = new CD_Rol();
        }

        // Método para obtener todos los roles
        public DataTable ObtenerRoles()
        {
            DataTable roles = _cdRol.ObtenerRoles();

            if (roles == null || roles.Rows.Count == 0)
                throw new Exception("No se encontraron roles en la base de datos.");

            return roles;
        }
    }
}
