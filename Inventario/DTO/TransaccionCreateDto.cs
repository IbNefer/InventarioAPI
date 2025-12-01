namespace InventarioAPI.DTO;
public class TransaccionCreateDto
{
    public int ProductoId { get; set; }
    public int TipoTransaccionId { get; set; } 
    public int Cantidad { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
}