using ElLapiz.Data;
using ElLapiz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermisoController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public PermisoController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Permiso
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Permiso>>> GetPermisos()
        {
            return await _context.Permiso
                .Include(p => p.oRol)
                .ToListAsync();
        }

        // GET: api/Permiso/rol/5
        [HttpGet("rol/{idRol}")]
        public async Task<ActionResult<IEnumerable<Permiso>>> GetPermisosPorRol(int idRol)
        {
            var permisos = await _context.Permiso
                .Include(p => p.oRol)
                .Where(p => p.IdRol == idRol)
                .ToListAsync();

            return permisos;
        }

        // GET: api/Permiso/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Permiso>> GetPermiso(int id)
        {
            var permiso = await _context.Permiso
                .Include(p => p.oRol)
                .FirstOrDefaultAsync(p => p.IdRol == id);

            if (permiso == null)
            {
                return NotFound(new { mensaje = "Permiso no encontrado" });
            }

            return permiso;
        }

        // POST: api/Permiso
        [HttpPost]
        public async Task<ActionResult<Permiso>> PostPermiso(Permiso permiso)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el rol existe
            var rolExiste = await _context.Rol.AnyAsync(r => r.IdRol == permiso.IdRol);

            if (!rolExiste)
            {
                return BadRequest(new { mensaje = "El rol especificado no existe" });
            }

            // Verificar que no exista el mismo permiso para el rol
            var permisoExiste = await _context.Permiso
                .AnyAsync(p => p.IdRol == permiso.IdRol && p.NombreMenu == permiso.NombreMenu);

            if (permisoExiste)
            {
                return BadRequest(new { mensaje = "Este permiso ya existe para el rol especificado" });
            }

            permiso.FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            _context.Permiso.Add(permiso);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPermiso), new { id = permiso.IdRol }, permiso);
        }

        // DELETE: api/Permiso/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePermiso(int id)
        {
            var permiso = await _context.Permiso.FindAsync(id);

            if (permiso == null)
            {
                return NotFound(new { mensaje = "Permiso no encontrado" });
            }

            _context.Permiso.Remove(permiso);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Permiso eliminado correctamente" });
        }
    }
}