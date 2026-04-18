using System.Collections.Generic;
using System.Linq;

namespace Lab4_Productos_C12486.Models
{
    public static class ProductoRepositorio
    {
        private static List<Producto> productos = new List<Producto>();
        private static int nextId = 1;

        public static List<Producto> ObtenerTodos()
        {
            return productos;
        }

        public static Producto ObtenerPorId(int id)
        {
            return productos.FirstOrDefault(p => p.Id == id);
        }

        public static void Agregar(Producto producto)
        {
            producto.Id = nextId++;
            productos.Add(producto);
        }

        public static void Actualizar(Producto producto)
        {
            var existente = ObtenerPorId(producto.Id);
            if (existente != null)
            {
                existente.Nombre = producto.Nombre;
                existente.Categoria = producto.Categoria;
                existente.Precio = producto.Precio;
            }
        }

        public static void Eliminar(int id)
        {
            var producto = ObtenerPorId(id);
            if (producto != null)
            {
                productos.Remove(producto);
            }
        }
    }
}
