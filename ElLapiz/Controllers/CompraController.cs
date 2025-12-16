using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompraController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public CompraController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Compra
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Compra>>> GetCompras()
        {
            return await _context.Compra
                .Include(c => c.oUsuario)
                .Include(c => c.oProveedor)
                .Include(c => c.oDetalleCompra)
                    .ThenInclude(dc => dc.oProducto)
                .OrderByDescending(c => c.IdCompra)
                .ToListAsync();
        }

        // GET: api/Compra/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Compra>> GetCompra(int id)
        {
            var compra = await _context.Compra
                .Include(c => c.oUsuario)
                .Include(c => c.oProveedor)
                .Include(c => c.oDetalleCompra)
                    .ThenInclude(dc => dc.oProducto)
                .FirstOrDefaultAsync(c => c.IdCompra == id);

            if (compra == null)
            {
                return NotFound(new { mensaje = "Compra no encontrada" });
            }

            return compra;
        }

        // GET: api/Compra/proveedor/5
        [HttpGet("proveedor/{idProveedor}")]
        public async Task<ActionResult<IEnumerable<Compra>>> GetComprasPorProveedor(int idProveedor)
        {
            var compras = await _context.Compra
                .Include(c => c.oUsuario)
                .Include(c => c.oProveedor)
                .Where(c => c.IdProveedor == idProveedor)
                .OrderByDescending(c => c.IdCompra)
                .ToListAsync();

            return compras;
        }

        // GET: api/Compra/rango?fechaInicio=2024-01-01&fechaFin=2024-12-31
        [HttpGet("rango")]
        public async Task<ActionResult<IEnumerable<Compra>>> GetComprasPorRango(string fechaInicio, string fechaFin)
        {
            var compras = await _context.Compra
                .Include(c => c.oUsuario)
                .Include(c => c.oProveedor)
                .Where(c => string.Compare(c.FechaRegistro, fechaInicio) >= 0 &&
                           string.Compare(c.FechaRegistro, fechaFin) <= 0)
                .OrderByDescending(c => c.IdCompra)
                .ToListAsync();

            return compras;
        }

        // POST: api/Compra
        [HttpPost]
        public async Task<ActionResult<Compra>> PostCompra(Compra compra)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verificar que el usuario existe
                var usuarioExiste = await _context.Usuario
                    .AnyAsync(u => u.IdUsuario == compra.IdUsuario);

                if (!usuarioExiste)
                {
                    return BadRequest(new { mensaje = "El usuario especificado no existe" });
                }

                // Verificar que el proveedor existe
                var proveedorExiste = await _context.Proveedor
                    .AnyAsync(p => p.IdProveedor == compra.IdProveedor && p.Estado == true);

                if (!proveedorExiste)
                {
                    return BadRequest(new { mensaje = "El proveedor especificado no existe o está inactivo" });
                }

                // Verificar que hay detalles de compra
                if (compra.oDetalleCompra == null || !compra.oDetalleCompra.Any())
                {
                    return BadRequest(new { mensaje = "Debe incluir al menos un producto en la compra" });
                }

                // Establecer fecha de registro
                compra.FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Guardar la compra
                _context.Compra.Add(compra);
                await _context.SaveChangesAsync();

                // Procesar cada detalle de compra
                foreach (var detalle in compra.oDetalleCompra)
                {
                    detalle.IdDetalle_Compra = compra.IdCompra;
                    detalle.FechaRegistro = compra.FechaRegistro;

                    // Actualizar stock del producto
                    var producto = await _context.Producto.FindAsync(detalle.IdProducto);
                    if (producto != null)
                    {
                        producto.Stock += detalle.Cantidad;
                        producto.PrecioCompra = detalle.PrecioCompra;
                        producto.PrecioVenta = detalle.PrecioVenta;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Cargar las relaciones para devolver la compra completa
                var compraCreada = await _context.Compra
                    .Include(c => c.oUsuario)
                    .Include(c => c.oProveedor)
                    .Include(c => c.oDetalleCompra)
                        .ThenInclude(dc => dc.oProducto)
                    .FirstOrDefaultAsync(c => c.IdCompra == compra.IdCompra);

                return CreatedAtAction(nameof(GetCompra),
                    new { id = compra.IdCompra }, compraCreada);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al procesar la compra", detalle = ex.Message });
            }
        }

        // DELETE: api/Compra/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompra(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var compra = await _context.Compra
                    .Include(c => c.oDetalleCompra)
                        .ThenInclude(dc => dc.oProducto)
                    .FirstOrDefaultAsync(c => c.IdCompra == id);

                if (compra == null)
                {
                    return NotFound(new { mensaje = "Compra no encontrada" });
                }

                // Revertir el stock de los productos
                foreach (var detalle in compra.oDetalleCompra)
                {
                    if (detalle.oProducto != null)
                    {
                        detalle.oProducto.Stock -= detalle.Cantidad;

                        if (detalle.oProducto.Stock < 0)
                        {
                            return BadRequest(new { mensaje = $"No se puede eliminar la compra porque generaría stock negativo en el producto {detalle.oProducto.Nombre}" });
                        }
                    }
                }

                // Eliminar detalles de compra
                _context.Detalle_Compra.RemoveRange(compra.oDetalleCompra);

                // Eliminar la compra
                _context.Compra.Remove(compra);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { mensaje = "Compra eliminada correctamente" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al eliminar la compra", detalle = ex.Message });
            }
        }

        // GET: api/Compra/total-mes
        [HttpGet("total-mes")]
        public async Task<ActionResult<object>> GetTotalComprasMes()
        {
            var fechaActual = DateTime.Now.ToString("yyyy-MM");

            var totalMes = await _context.Compra
                .Where(c => c.FechaRegistro.StartsWith(fechaActual))
                .SumAsync(c => c.MontoTotal);

            var cantidadCompras = await _context.Compra
                .Where(c => c.FechaRegistro.StartsWith(fechaActual))
                .CountAsync();

            return new { totalMes, cantidadCompras };
        }
    }
}