using System;
using System.Data;
using ElLapiz.Data;
using ElLapiz.Models;
using ElLapiz.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ConeccionContext _context;
        private readonly JwtTokenGenerator _jwtGenerador;
        public LoginController(JwtTokenGenerator jwtTokenGenerador, ConeccionContext context)
        {
            _jwtGenerador = jwtTokenGenerador;
            _context = context;
        }

        // POST: api/login
        [HttpPost("login")]
        public async Task<IActionResult> PostLogin(LoginDto usuariodto)
        {
            var user = await _context.Usuario
                .FirstOrDefaultAsync(u => u.Email == usuariodto.Email);

            if (user == null)
                return Unauthorized("Correo o contraseña incorrectos");

            //Verificar contraseña hasheada
            if (!BCrypt.Net.BCrypt.Verify(usuariodto.Contraseña, user.Contraseña))
                return Unauthorized("Correo o conutraseña incorrectos");

            // Generar token
            var token = _jwtGenerador.GeneradorToken(user.Email, user.IdRol);

            return Ok(new
            {
                token,
                user = new { user.IdUsuario, user.IdRol, user.Email, user.Nombre }
            }); 
        }

        
        [HttpPost("RegistrarCliente")]
        public async Task<IActionResult> RegistrarCliente(Usuario dto)
        {
            if (_context.Usuario.Any(u => u.Email == dto.Email))
                return BadRequest("El usuario ya existe.");

            var user = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                Telefono = dto.Telefono,
                IdRol = 2, // Cliente
                Contraseña = BCrypt.Net.BCrypt.HashPassword(dto.Contraseña)
            };

            _context.Usuario.Add(user);
            await _context.SaveChangesAsync();

            return Ok("Cliente registrado correctamente.");
        }

    }
}
