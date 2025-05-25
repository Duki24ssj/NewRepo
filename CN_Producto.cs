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
    public class CN_Producto
    {
        private CD_Producto _cdProducto;

        public CN_Producto()
        {
            _cdProducto = new CD_Producto();
        }

        // Método para obtener todos los productos
        public DataTable ObtenerProductos()
        {
            return _cdProducto.ObtenerProductos();
        }

        // Método para obtener un producto por su ID
        public Producto ObtenerProductoPorId(int id)
        {
            return _cdProducto.ObtenerProductoPorId(id);
        }

        // Método para crear un nuevo producto
        public void CrearProducto(Producto producto)
        {
            if (string.IsNullOrEmpty(producto.Nombre))
            {
                throw new ArgumentException("El nombre del producto no puede estar vacío.");
            }

            if (producto.Cantidad_Disponible < 0)
            {
                throw new ArgumentException("La cantidad disponible no puede ser negativa.");
            }

            _cdProducto.CrearProducto(producto);
        }

        // Método para actualizar un producto
        public void ActualizarProducto(Producto producto)
        {
            if (producto.ID_Producto <= 0)
            {
                throw new ArgumentException("ID de producto no válido.");
            }

            _cdProducto.ActualizarProducto(producto);
        }

        // Método para eliminar un producto
        public void EliminarProducto(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("ID de producto no válido.");
            }

            _cdProducto.EliminarProducto(id);
        }
    }
}
