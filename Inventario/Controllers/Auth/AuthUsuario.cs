using Inventario.Data;
using InventarioAPI.DTO.Account;
using InventarioAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous] // Permite acceso sin token a todo el controlador
    public class AuthUsuario : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthUsuario(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
            bool usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.Username == dto.Username);

            if (usuarioExiste)
            {
                return BadRequest("El nombre de usuario ya existe.");
            }

            var nuevoUsuario = new Usuario
            {
                Username = dto.Username,
                Password = dto.Password
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return Ok("Usuario registrado exitosamente.");
        }

    }
}