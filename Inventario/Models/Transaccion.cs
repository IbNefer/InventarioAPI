using Inventario.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioAPI.Models
{
    public class Transaccion
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }
        public Productos Producto { get; set; }

        public int TipoTransaccionId { get; set; }
        public TipoTransaccion TipoTransaccion { get; set; }

        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}
