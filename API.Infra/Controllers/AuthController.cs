using API.Infra.Data;
using API.Infra.DTOs;
using API.Infra.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Infra.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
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
            var token = GenerarTokenJWT(usuario.Email);
            return Ok(new { email = usuario.Email, token = token });
        }

        private string GenerarTokenJWT(string email)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: new[] { new Claim(ClaimTypes.Name, email) },
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}

