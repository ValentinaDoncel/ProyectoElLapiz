using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public CategoriaController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Categoria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        {
            return await _context.Categoria
                .Where(c => c.Estado == true)
                .ToListAsync();
        }

        // GET: api/Categoria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetCategoria(int id)
        {
            var categoria = await _context.Categoria.FindAsync(id);

            if (categoria == null)
            {
                return NotFound(new { mensaje = "Categoría no encontrada" });
            }

            return categoria;
        }

        // POST: api/Categoria
        [HttpPost]
        public async Task<ActionResult<Categoria>> PostCategoria(Categoria categoria)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar si ya existe una categoría con la misma descripción
            var categoriaExiste = await _context.Categoria
                .AnyAsync(c => c.Descripcion.ToLower() == categoria.Descripcion.ToLower());

            if (categoriaExiste)
            {
                return BadRequest(new { mensaje = "Ya existe una categoría con esta descripción" });
            }

            categoria.FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            categoria.Estado = true;

            _context.Categoria.Add(categoria);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategoria), new { id = categoria.IdCategoria }, categoria);
        }

        // PUT: api/Categoria/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoria(int id, Categoria categoria)
        {
            if (id != categoria.IdCategoria)
            {
                return BadRequest(new { mensaje = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar si existe otra categoría con la misma descripción
            var categoriaExiste = await _context.Categoria
                .AnyAsync(c => c.Descripcion.ToLower() == categoria.Descripcion.ToLower() && c.IdCategoria != id);

            if (categoriaExiste)
            {
                return BadRequest(new { mensaje = "Ya existe otra categoría con esta descripción" });
            }

            _context.Entry(categoria).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoriaExists(id))
                {
                    return NotFound(new { mensaje = "Categoría no encontrada" });
                }
                throw;
            }

            return Ok(new { mensaje = "Categoría actualizada correctamente" });
        }

        // DELETE: api/Categoria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var categoria = await _context.Categoria.FindAsync(id);

            if (categoria == null)
            {
                return NotFound(new { mensaje = "Categoría no encontrada" });
            }

            // Verificar si hay productos asociados
            var tieneProductos = await _context.Producto
                .AnyAsync(p => p.IdCategoria == id && p.Estado == true);

            if (tieneProductos)
            {
                return BadRequest(new { mensaje = "No se puede eliminar la categoría porque tiene productos asociados" });
            }

            // Eliminación lógica
            categoria.Estado = false;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Categoría eliminada correctamente" });
        }

        private bool CategoriaExists(int id)
        {
            return _context.Categoria.Any(e => e.IdCategoria == id);
        }
    }
}
