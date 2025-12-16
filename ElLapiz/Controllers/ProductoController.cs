using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public ProductoController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Producto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Producto
                .Include(p => p.oCategoria)
                .Where(p => p.Estado == true)
                .ToListAsync();
        }

        // GET: api/Producto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            var producto = await _context.Producto
                .Include(p => p.oCategoria)
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            return producto;
        }

        // GET: api/Producto/codigo/ABC123
        [HttpGet("codigo/{codigo}")]
        public async Task<ActionResult<Producto>> GetProductoPorCodigo(string codigo)
        {
            var producto = await _context.Producto
                .Include(p => p.oCategoria)
                .FirstOrDefaultAsync(p => p.Codigo == codigo && p.Estado == true);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            return producto;
        }

        // GET: api/Producto/categoria/5
        [HttpGet("categoria/{idCategoria}")]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductosPorCategoria(int idCategoria)
        {
            var productos = await _context.Producto
                .Include(p => p.oCategoria)
                .Where(p => p.IdCategoria == idCategoria && p.Estado == true)
                .ToListAsync();

            return productos;
        }

        // GET: api/Producto/buscar?termino=lapiz
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Producto>>> BuscarProductos(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return BadRequest(new { mensaje = "Debe proporcionar un término de búsqueda" });
            }

            var productos = await _context.Producto
                .Where(p => p.Estado == true &&
                    (p.Nombre.Contains(termino) ||
                     p.Descripcion.Contains(termino) ||
                     p.Codigo.Contains(termino)))
                .ToListAsync();

            return productos;
        }

        // POST: api/Producto
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que la categoría existe
            var categoriaExiste = await _context.Categoria
                .AnyAsync(c => c.IdCategoria == producto.IdCategoria && c.Estado == true);

            if (!categoriaExiste)
            {
                return BadRequest(new { mensaje = "La categoría especificada no existe o está inactiva" });
            }

            // Verificar que el código no esté duplicado
            var codigoExiste = await _context.Producto
                .AnyAsync(p => p.Codigo == producto.Codigo);

            if (codigoExiste)
            {
                return BadRequest(new { mensaje = "Ya existe un producto con este código" });
            }

            producto.FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            producto.Estado = true;

            _context.Producto.Add(producto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProducto),
                new { id = producto.IdProducto }, producto);
        }

        // PUT: api/Producto/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, Producto producto)
        {
            if (id != producto.IdProducto)
            {
                return BadRequest(new { mensaje = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que la categoría existe
            var categoriaExiste = await _context.Categoria
                .AnyAsync(c => c.IdCategoria == producto.IdCategoria && c.Estado == true);

            if (!categoriaExiste)
            {
                return BadRequest(new { mensaje = "La categoría especificada no existe o está inactiva" });
            }

            // Verificar que el código no esté duplicado en otro producto
            var codigoExiste = await _context.Producto
                .AnyAsync(p => p.Codigo == producto.Codigo && p.IdProducto != id);

            if (codigoExiste)
            {
                return BadRequest(new { mensaje = "Ya existe otro producto con este código" });
            }

            _context.Entry(producto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(id))
                {
                    return NotFound(new { mensaje = "Producto no encontrado" });
                }
                throw;
            }

            return Ok(new { mensaje = "Producto actualizado correctamente" });
        }

        // DELETE: api/Producto/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Producto.FindAsync(id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            // Eliminación lógica
            producto.Estado = false;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Producto eliminado correctamente" });
        }

        // PATCH: api/Producto/5/stock
        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> ActualizarStock(int id, [FromBody] int cantidad)
        {
            var producto = await _context.Producto.FindAsync(id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            producto.Stock += cantidad;

            if (producto.Stock < 0)
            {
                return BadRequest(new { mensaje = "Stock insuficiente" });
            }

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Stock actualizado correctamente", stock = producto.Stock });
        }

        private bool ProductoExists(int id)
        {
            return _context.Producto.Any(e => e.IdProducto == id);
        }
    }
}