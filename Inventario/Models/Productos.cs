using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Inventario.Models
{
    public class Productos
    {
        public int IdProducto { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public double PrecioVenta { get; set; }

        public DateTime FechaCreacion { get; set; }
        public DateTime UltimaFechaActualizacion { get; set; }

        public int MinimoExistencia { get; set; }
        public int CantidadActual { get; set; }

        public bool Activo { get; set; } = true;


        [JsonIgnore] 
        public int IgnoreOnPost => IdProducto;
    }
}
