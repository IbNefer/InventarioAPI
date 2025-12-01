using InventarioAPI.DTO;
using Inventario.Models;

namespace InventarioAPI.Models
{
    public class MovimientosInventario

    {
        public int Id { get; set; }

        public int ProductoId { get; set; }
        public Productos Producto { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;
        public DateTime UltimaFechaActualizacion { get; set; } = DateTime.Now;

        public int Cantidad { get; set; }

        public int TipoTransaccionId { get; set; }
        public TipoTransaccion TipoTransaccion { get; set; }
    }
}
