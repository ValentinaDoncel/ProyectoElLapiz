using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedorController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public ProveedorController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Proveedor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proveedor>>> GetProveedores()
        {
            return await _context.Proveedor
                .Where(p => p.Estado == true)
                .ToListAsync();
        }

        // GET: api/Proveedor/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Proveedor>> GetProveedor(int id)
        {
            var proveedor = await _context.Proveedor.FindAsync(id);

            if (proveedor == null)
            {
                return NotFound(new { mensaje = "Proveedor no encontrado" });
            }

            return proveedor;
        }

        // GET: api/Proveedor/documento/12345678
        [HttpGet("documento/{documento}")]
        public async Task<ActionResult<Proveedor>> GetProveedorPorDocumento(string documento)
        {
            var proveedor = await _context.Proveedor
                .FirstOrDefaultAsync(p => p.Documento == documento && p.Estado == true);

            if (proveedor == null)
            {
                return NotFound(new { mensaje = "Proveedor no encontrado" });
            }

            return proveedor;
        }

        // GET: api/Proveedor/buscar?termino=distribuidora
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Proveedor>>> BuscarProveedores(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return BadRequest(new { mensaje = "Debe proporcionar un término de búsqueda" });
            }

            var proveedores = await _context.Proveedor
                .Where(p => p.Estado == true &&
                    (p.RazonSocial.Contains(termino) ||
                     p.Documento.Contains(termino) ||
                     p.Correo.Contains(termino)))
                .ToListAsync();

            return proveedores;
        }

        // POST: api/Proveedor
        [HttpPost]
        public async Task<ActionResult<Proveedor>> PostProveedor(Proveedor proveedor)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el documento no esté duplicado
            var documentoExiste = await _context.Proveedor
                .AnyAsync(p => p.Documento == proveedor.Documento);

            if (documentoExiste)
            {
                return BadRequest(new { mensaje = "Ya existe un proveedor con este documento" });
            }

            // Verificar que el correo no esté duplicado
            if (!string.IsNullOrEmpty(proveedor.Correo))
            {
                var correoExiste = await _context.Proveedor
                    .AnyAsync(p => p.Correo == proveedor.Correo);

                if (correoExiste)
                {
                    return BadRequest(new { mensaje = "Ya existe un proveedor con este correo" });
                }
            }

            proveedor.FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            proveedor.Estado = true;

            _context.Proveedor.Add(proveedor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProveedor),
                new { id = proveedor.IdProveedor }, proveedor);
        }

        // PUT: api/Proveedor/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProveedor(int id, Proveedor proveedor)
        {
            if (id != proveedor.IdProveedor)
            {
                return BadRequest(new { mensaje = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el documento no esté duplicado en otro proveedor
            var documentoExiste = await _context.Proveedor
                .AnyAsync(p => p.Documento == proveedor.Documento && p.IdProveedor != id);

            if (documentoExiste)
            {
                return BadRequest(new { mensaje = "Ya existe otro proveedor con este documento" });
            }

            // Verificar que el correo no esté duplicado en otro proveedor
            if (!string.IsNullOrEmpty(proveedor.Correo))
            {
                var correoExiste = await _context.Proveedor
                    .AnyAsync(p => p.Correo == proveedor.Correo && p.IdProveedor != id);

                if (correoExiste)
                {
                    return BadRequest(new { mensaje = "Ya existe otro proveedor con este correo" });
                }
            }

            _context.Entry(proveedor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProveedorExists(id))
                {
                    return NotFound(new { mensaje = "Proveedor no encontrado" });
                }
                throw;
            }

            return Ok(new { mensaje = "Proveedor actualizado correctamente" });
        }

        // DELETE: api/Proveedor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProveedor(int id)
        {
            var proveedor = await _context.Proveedor.FindAsync(id);

            if (proveedor == null)
            {
                return NotFound(new { mensaje = "Proveedor no encontrado" });
            }

            // Verificar si hay compras asociadas
            var tieneCompras = await _context.Compra
                .AnyAsync(c => c.IdProveedor == id);

            if (tieneCompras)
            {
                return BadRequest(new { mensaje = "No se puede eliminar el proveedor porque tiene compras registradas" });
            }

            // Eliminación lógica
            proveedor.Estado = false;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Proveedor eliminado correctamente" });
        }

        private bool ProveedorExists(int id)
        {
            return _context.Proveedor.Any(e => e.IdProveedor == id);
        }
    }
}
