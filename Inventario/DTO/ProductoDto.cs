using System.ComponentModel.DataAnnotations;

namespace InventarioAPI.DTO
{
    public class ProductoCreateDto
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string CodigoProducto { get; set; } = string.Empty;
        [Required]
        public string Descripcion { get; set; } = string.Empty;
        [Required]
        public decimal PrecioVenta { get; set; }

        [Required]
        public int CantidadActual { get; set; }
        [Required]
        public int MinimoExistencia { get; set; }
    }

    public class ProductoUpdateDto
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Descripcion { get; set; } = string.Empty;
        [Required]
        public decimal PrecioVenta { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;

        public int CantidadActual { get; set; }
        public int MinimoExistencia { get; set; }
    }
}
