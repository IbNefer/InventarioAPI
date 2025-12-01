using Inventario.Models;

namespace InventarioAPI.Models
{
    public class InventarioProducto
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }
        public Productos Producto { get; set; }

        public int Existencia { get; set; }

        public DateTime UltimaActualizacion { get; set; }

    }
}
