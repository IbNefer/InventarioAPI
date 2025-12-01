using Inventario.Data;
using Inventario.Models;
using InventarioAPI.DTO;
using InventarioAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpPost]
        public async Task<IActionResult> CrearProducto([FromBody] ProductoCreateDto dto)
        {
            // Validar código único
            var existe = await _context.Producto
                .AnyAsync(p => p.CodigoProducto == dto.CodigoProducto);

            if (existe)
                return BadRequest($"Ya existe un producto con el código '{dto.CodigoProducto}'.");

            // Crear producto
            var producto = new Productos
            {
                CodigoProducto = dto.CodigoProducto,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                PrecioVenta = (double)dto.PrecioVenta,
                CantidadActual = dto.CantidadActual,
                MinimoExistencia = dto.MinimoExistencia,
                FechaCreacion = DateTime.Now,
                UltimaFechaActualizacion = DateTime.Now,
                Activo = true
            };

            _context.Producto.Add(producto);
            await _context.SaveChangesAsync();

            // Crear registro en Inventario
            var inventario = new InventarioProducto
            {
                ProductoId = producto.IdProducto,
                Existencia = producto.CantidadActual,
                UltimaActualizacion = DateTime.Now
            };

            _context.Inventarios.Add(inventario);
            await _context.SaveChangesAsync();

            if (producto.CantidadActual <= producto.MinimoExistencia)
            {
                return Ok(new
                {
                    message = "Producto creado, pero el inventario inicial está por debajo del mínimo.",
                    producto
                });
            }

            return Ok(new
            {
                message = "Producto creado correctamente.",
                producto
            });
        }




        [HttpGet]
        public async Task<IActionResult> GetProductos()
        {
                var productos = (await _context.Producto
                    .FromSqlRaw("EXEC ReadProducto")
                    .ToListAsync())
                    .Where(p => p.Activo == true);

                return Ok(productos);
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductoById(int id)
        {
            var parameter = new SqlParameter("@IdProducto", id);
            var producto = await _context.Producto
                .FromSqlRaw("EXEC ReadProducto @IdProducto", parameter)
                .ToListAsync();

            return Ok(producto.First());
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProducto(int id, [FromBody] ProductoUpdateDto dto)
        {
            var producto = await _context.Producto.FindAsync(id);
            if (producto == null)
                return NotFound("Producto no encontrado.");

            producto.CodigoProducto = dto.CodigoProducto;
            producto.Nombre = dto.Nombre;
            producto.Descripcion = dto.Descripcion;
            producto.PrecioVenta = (double)dto.PrecioVenta;
            producto.CantidadActual = dto.CantidadActual;
            producto.MinimoExistencia = dto.MinimoExistencia;
            producto.UltimaFechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            if (producto.CantidadActual <= producto.MinimoExistencia)
            {
                return Ok(new
                {
                    message = "Producto actualizado, pero el inventario está por debajo del mínimo.",
                    producto
                });
            }

            return Ok(new
            {
                message = "Producto actualizado correctamente.",
                producto
            });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Producto.FindAsync(id);

            if (producto == null)
                return NotFound("Producto no encontrado.");

            producto.Activo = false;

         
            producto.UltimaFechaActualizacion = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok("Producto desactivado correctamente.");
        }

        [HttpDelete("By{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProductoForce(int id)
        {
            var producto = await _context.Producto.FindAsync(id);

            if (producto == null)
                return NotFound("Producto no encontrado.");

            try
            {
                _context.Producto.Remove(producto);
                await _context.SaveChangesAsync();

                return Ok("Producto eliminado físicamente de la base de datos.");
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "No se pudo eliminar el producto.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

    }
}
