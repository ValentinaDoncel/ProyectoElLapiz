using ElLapiz.Data;
using ElLapiz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NegocioController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public NegocioController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Negocio
        [HttpGet]
        public async Task<ActionResult<Negocio>> GetNegocio()
        {
            // Asumiendo que solo hay un registro de negocio
            var negocio = await _context.Negocio.FirstOrDefaultAsync();

            if (negocio == null)
            {
                return NotFound(new { mensaje = "No hay información del negocio configurada" });
            }

            return negocio;
        }

        // POST: api/Negocio
        [HttpPost]
        public async Task<ActionResult<Negocio>> PostNegocio(Negocio negocio)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar si ya existe un negocio
            var negocioExiste = await _context.Negocio.AnyAsync();

            if (negocioExiste)
            {
                return BadRequest(new { mensaje = "Ya existe información del negocio. Use PUT para actualizar." });
            }

            _context.Negocio.Add(negocio);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNegocio), new { id = negocio.IdNegocio }, negocio);
        }

        // PUT: api/Negocio/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutNegocio(int id, Negocio negocio)
        {
            if (id != negocio.IdNegocio)
            {
                return BadRequest(new { mensaje = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Entry(negocio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Negocio.Any(e => e.IdNegocio == id))
                {
                    return NotFound(new { mensaje = "Negocio no encontrado" });
                }
                throw;
            }

            return Ok(new { mensaje = "Información del negocio actualizada correctamente" });
        }
    }
}
