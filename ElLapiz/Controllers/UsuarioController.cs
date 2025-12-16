using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public UsuarioController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Usuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsuarios()
        {
            var usuarios = await _context.Usuario
                .Select(u => new
                {
                    u.IdUsuario,
                    u.Nombre,
                    u.Email,
                    u.Telefono,
                    u.IdRol
                })
                .ToListAsync();

            return usuarios.Cast<object>().ToList();
        }

        // GET: api/Usuario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetUsuario(int id)
        {
            var usuario = await _context.Usuario
                .Where(u => u.IdUsuario == id)
                .Select(u => new
                {
                    u.IdUsuario,
                    u.Nombre,
                    u.Email,
                    u.Telefono,
                    u.IdRol
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            return usuario;
        }

        // GET: api/Usuario/email/usuario@correo.com
        [HttpGet("email/{email}")]
        public async Task<ActionResult<object>> GetUsuarioPorEmail(string email)
        {
            var usuario = await _context.Usuario
                .Where(u => u.Email == email)
                .Select(u => new
                {
                    u.IdUsuario,
                    u.Nombre,
                    u.Email,
                    u.Telefono,
                    u.IdRol
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            return usuario;
        }

        // POST: api/Usuario
        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(UsuarioDto usuarioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el rol existe
            var rolExiste = await _context.Rol
                .AnyAsync(r => r.IdRol == usuarioDto.IdRol);

            if (!rolExiste)
            {
                return BadRequest(new { mensaje = "El rol especificado no existe" });
            }

            // Verificar que el email no esté duplicado
            var emailExiste = await _context.Usuario
                .AnyAsync(u => u.Email == usuarioDto.Email);

            if (emailExiste)
            {
                return BadRequest(new { mensaje = "Ya existe un usuario con este email" });
            }

            // Hash de la contraseña (aquí deberías usar un método de hash real)
            // Por ejemplo: BCrypt.Net.BCrypt.HashPassword(usuarioDto.Contraseña)
            var usuario = new Usuario
            {
                Nombre = usuarioDto.Nombre,
                Email = usuarioDto.Email,
                Telefono = usuarioDto.Telefono,
                IdRol = usuarioDto.IdRol,
                Contraseña = BCrypt.Net.BCrypt.HashPassword(usuarioDto.Contraseña)
            };

            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsuario),
                new { id = usuario.IdUsuario },
                new
                {
                    usuario.IdUsuario,
                    usuario.Nombre,
                    usuario.Email,
                    usuario.Telefono,
                    usuario.IdRol
                });
        }

        // PUT: api/Usuario/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, Usuario usuario)
        {
            if (id != usuario.IdUsuario)
            {
                return BadRequest(new { mensaje = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el rol existe
            var rolExiste = await _context.Rol
                .AnyAsync(r => r.IdRol == usuario.IdRol);

            if (!rolExiste)
            {
                return BadRequest(new { mensaje = "El rol especificado no existe" });
            }

            // Verificar que el email no esté duplicado en otro usuario
            var emailExiste = await _context.Usuario
                .AnyAsync(u => u.Email == usuario.Email && u.IdUsuario != id);

            if (emailExiste)
            {
                return BadRequest(new { mensaje = "Ya existe otro usuario con este email" });
            }

            _context.Entry(usuario).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExists(id))
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }
                throw;
            }

            return Ok(new { mensaje = "Usuario actualizado correctamente" });
        }

        // PUT: api/Usuario/5/cambiar-contraseña
        [HttpPut("{id}/cambiar-contraseña")]
        public async Task<IActionResult> CambiarContraseña(int id, [FromBody] string nuevaContraseña)
        {
            var usuario = await _context.Usuario.FindAsync(id);

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            if (string.IsNullOrWhiteSpace(nuevaContraseña))
            {
                return BadRequest(new { mensaje = "La contraseña no puede estar vacía" });
            }

            // Hash de la contraseña (aquí deberías usar un método de hash real)
            usuario.Contraseña = nuevaContraseña; // IMPORTANTE: Hash esto en producción

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Contraseña actualizada correctamente" });
        }

        // DELETE: api/Usuario/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuario.FindAsync(id);

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            // Verificar si tiene ventas o compras asociadas
            var tieneOperaciones = await _context.Venta.AnyAsync(v => v.IdUsuario == id) ||
                                   await _context.Compra.AnyAsync(c => c.IdUsuario == id);

            if (tieneOperaciones)
            {
                return BadRequest(new { mensaje = "No se puede eliminar el usuario porque tiene operaciones registradas" });
            }

            _context.Usuario.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario eliminado correctamente" });
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuario.Any(e => e.IdUsuario == id);
        }
    }
}