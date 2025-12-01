using Inventario.Data;
using InventarioAPI.DTO;
using InventarioAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransaccionesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TransaccionesController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> RegistrarTransaccion([FromBody] TransaccionCreateDto dto)
        {
            var producto = await _context.Producto.FindAsync(dto.ProductoId);

            if (producto == null)
                return NotFound("Producto no encontrado.");

            var tipo = await _context.TipoTransacciones.FindAsync(dto.TipoTransaccionId);

            if (tipo == null)
                return NotFound("Tipo de transacción no válido.");


            if (tipo.Nombre.Equals("Entrada", StringComparison.OrdinalIgnoreCase))
            {
                producto.CantidadActual += dto.Cantidad;
            }
            else if (tipo.Nombre.Equals("Salida", StringComparison.OrdinalIgnoreCase))
            {
                if (producto.CantidadActual < dto.Cantidad)
                    return BadRequest("No hay suficiente inventario.");

                producto.CantidadActual -= dto.Cantidad;

                if (producto.CantidadActual <= producto.MinimoExistencia)
                {
                    Console.WriteLine("Advertencia: Inventario por debajo del mínimo.");
                }
            }

            producto.UltimaFechaActualizacion = DateTime.Now;

            var transaccion = new Transaccion
            {
                ProductoId = dto.ProductoId,
                TipoTransaccionId = dto.TipoTransaccionId,
                Cantidad = dto.Cantidad,
            };

            _context.Transacciones.Add(transaccion);

            await _context.SaveChangesAsync();

            return Ok("Transacción registrada correctamente.");
        }
    }
}