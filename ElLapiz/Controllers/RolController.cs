using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public RolController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Rol
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rol>>> GetRoles()
        {
            return await _context.Rol.ToListAsync();
        }

        // GET: api/Rol/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Rol>> GetRol(int id)
        {
            var rol = await _context.Rol.FindAsync(id);

            if (rol == null)
            {
                return NotFound(new { mensaje = "Rol no encontrado" });
            }

            return rol;
        }

        // POST: api/Rol
        [HttpPost]
        public async Task<ActionResult<Rol>> PostRol(Rol rol)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que no exista un rol con la misma descripción
            var rolExiste = await _context.Rol
                .AnyAsync(r => r.Descripcion.ToLower() == rol.Descripcion.ToLower());

            if (rolExiste)
            {
                return BadRequest(new { mensaje = "Ya existe un rol con esta descripción" });
            }

            _context.Rol.Add(rol);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRol), new { id = rol.IdRol }, rol);
        }

        // PUT: api/Rol/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRol(int id, Rol rol)
        {
            if (id != rol.IdRol)
            {
                return BadRequest(new { mensaje = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que no exista otro rol con la misma descripción
            var rolExiste = await _context.Rol
                .AnyAsync(r => r.Descripcion.ToLower() == rol.Descripcion.ToLower() && r.IdRol != id);

            if (rolExiste)
            {
                return BadRequest(new { mensaje = "Ya existe otro rol con esta descripción" });
            }

            _context.Entry(rol).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Rol.Any(e => e.IdRol == id))
                {
                    return NotFound(new { mensaje = "Rol no encontrado" });
                }
                throw;
            }

            return Ok(new { mensaje = "Rol actualizado correctamente" });
        }

        // DELETE: api/Rol/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            var rol = await _context.Rol.FindAsync(id);

            if (rol == null)
            {
                return NotFound(new { mensaje = "Rol no encontrado" });
            }

            // Verificar si hay usuarios con este rol
            var tieneUsuarios = await _context.Usuario.AnyAsync(u => u.IdRol == id);

            if (tieneUsuarios)
            {
                return BadRequest(new { mensaje = "No se puede eliminar el rol porque tiene usuarios asignados" });
            }

            _context.Rol.Remove(rol);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Rol eliminado correctamente" });
        }
    }
}

