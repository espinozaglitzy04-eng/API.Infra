using API.Infra.Data;
using API.Infra.DTOs;
using API.Infra.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Infra.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(RegistroDto request)
        {
            // Validar si el usuario ya existe
            var existe = await _context.Users.AnyAsync(u => u.Email == request.Email);
            if (existe) return BadRequest("El usuario ya existe.");

            // Crear el nuevo usuario
            var nuevoUsuario = new User
            {
                Email = request.Email,
                Password = request.Password // NOTA: Luego le pondremos seguridad
            };

            _context.Users.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return Ok("¡Usuario registrado con éxito!");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            // 1. Buscar el usuario en la tabla de SQL
            var usuario = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            // 2. Validar existencia y coincidencia de contraseña
            if (usuario == null || usuario.Password != request.Password)
            {
                return BadRequest("Correo o contraseña incorrectos.");
            }



            // 3. Respuesta de éxito
            return Ok(new { mensaje = "Inicio de sesión exitoso", email = usuario.Email });
        }
    }
}
