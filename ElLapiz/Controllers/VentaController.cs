using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentaController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public VentaController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Venta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Venta>>> GetVentas()
        {
            return await _context.Venta
                .Include(v => v.oUsuario)
                .Include(v => v.oDetalle_Venta)
                    .ThenInclude(dv => dv.oProducto)
                        .ThenInclude(p => p.oCategoria)
                .OrderByDescending(v => v.IdVenta)
                .ToListAsync();
        }

        // GET: api/Venta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Venta>> GetVenta(int id)
        {
            var venta = await _context.Venta
                .Include(v => v.oUsuario)
                .Include(v => v.oDetalle_Venta)
                    .ThenInclude(dv => dv.oProducto)
                        .ThenInclude(p => p.oCategoria)
                .FirstOrDefaultAsync(v => v.IdVenta == id);

            if (venta == null)
            {
                return NotFound(new { mensaje = "Venta no encontrada" });
            }

            return venta;
        }

        // GET: api/Venta/numero-documento/FAC-001
        [HttpGet("numero-documento/{numeroDocumento}")]
        public async Task<ActionResult<Venta>> GetVentaPorNumeroDocumento(string numeroDocumento)
        {
            var venta = await _context.Venta
                .Include(v => v.oUsuario)
                .Include(v => v.oDetalle_Venta)
                    .ThenInclude(dv => dv.oProducto)
                .FirstOrDefaultAsync(v => v.NumeroDocumento == numeroDocumento);

            if (venta == null)
            {
                return NotFound(new { mensaje = "Venta no encontrada" });
            }

            return venta;
        }

        // GET: api/Venta/cliente/12345678
        [HttpGet("cliente/{documentoCliente}")]
        public async Task<ActionResult<IEnumerable<Venta>>> GetVentasPorCliente(string documentoCliente)
        {
            var ventas = await _context.Venta
                .Include(v => v.oUsuario)
                .Where(v => v.DocumentoCliente == documentoCliente)
                .OrderByDescending(v => v.IdVenta)
                .ToListAsync();

            return ventas;
        }

        // GET: api/Venta/rango?fechaInicio=2024-01-01&fechaFin=2024-12-31
        [HttpGet("rango")]
        public async Task<ActionResult<IEnumerable<Venta>>> GetVentasPorRango(string fechaInicio, string fechaFin)
        {
            var ventas = await _context.Venta
                .Include(v => v.oUsuario)
                .Where(v => string.Compare(v.FechaRegistro, fechaInicio) >= 0 &&
                           string.Compare(v.FechaRegistro, fechaFin) <= 0)
                .OrderByDescending(v => v.IdVenta)
                .ToListAsync();

            return ventas;
        }

        // POST: api/Venta
        [HttpPost]
        public async Task<ActionResult<Venta>> PostVenta(Venta venta)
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
                    .AnyAsync(u => u.IdUsuario == venta.IdUsuario);

                if (!usuarioExiste)
                {
                    return BadRequest(new { mensaje = "El usuario especificado no existe" });
                }

                // Verificar que hay detalles de venta
                if (venta.oDetalle_Venta == null || !venta.oDetalle_Venta.Any())
                {
                    return BadRequest(new { mensaje = "Debe incluir al menos un producto en la venta" });
                }

                // Verificar stock de productos
                foreach (var detalle in venta.oDetalle_Venta)
                {
                    var producto = await _context.Producto.FindAsync(detalle.IdProducto);

                    if (producto == null)
                    {
                        return BadRequest(new { mensaje = $"El producto con ID {detalle.IdProducto} no existe" });
                    }

                    if (producto.Stock < detalle.Cantidad)
                    {
                        return BadRequest(new { mensaje = $"Stock insuficiente para el producto {producto.Nombre}. Stock disponible: {producto.Stock}" });
                    }
                }

                // Establecer fecha de registro
                venta.FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Guardar la venta
                _context.Venta.Add(venta);
                await _context.SaveChangesAsync();

                // Procesar cada detalle de venta
                foreach (var detalle in venta.oDetalle_Venta)
                {
                    detalle.IdDetalle_Venta = venta.IdVenta;
                    detalle.FechaRegistro = venta.FechaRegistro;

                    // Actualizar stock del producto
                    var producto = await _context.Producto.FindAsync(detalle.IdProducto);
                    if (producto != null)
                    {
                        producto.Stock -= detalle.Cantidad;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Cargar las relaciones para devolver la venta completa
                var ventaCreada = await _context.Venta
                    .Include(v => v.oUsuario)
                    .Include(v => v.oDetalle_Venta)
                        .ThenInclude(dv => dv.oProducto)
                    .FirstOrDefaultAsync(v => v.IdVenta == venta.IdVenta);

                return CreatedAtAction(nameof(GetVenta),
                    new { id = venta.IdVenta }, ventaCreada);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al procesar la venta", detalle = ex.Message });
            }
        }

        // DELETE: api/Venta/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVenta(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var venta = await _context.Venta
                    .Include(v => v.oDetalle_Venta)
                        .ThenInclude(dv => dv.oProducto)
                    .FirstOrDefaultAsync(v => v.IdVenta == id);

                if (venta == null)
                {
                    return NotFound(new { mensaje = "Venta no encontrada" });
                }

                // Revertir el stock de los productos
                foreach (var detalle in venta.oDetalle_Venta)
                {
                    if (detalle.oProducto != null)
                    {
                        detalle.oProducto.Stock += detalle.Cantidad;
                    }
                }

                // Eliminar detalles de venta
                _context.Detalle_Venta.RemoveRange(venta.oDetalle_Venta);

                // Eliminar la venta
                _context.Venta.Remove(venta);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { mensaje = "Venta eliminada correctamente" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al eliminar la venta", detalle = ex.Message });
            }
        }

        // GET: api/Venta/total-mes
        [HttpGet("total-mes")]
        public async Task<ActionResult<object>> GetTotalVentasMes()
        {
            var fechaActual = DateTime.Now.ToString("yyyy-MM");

            var totalMes = await _context.Venta
                .Where(v => v.FechaRegistro.StartsWith(fechaActual))
                .SumAsync(v => v.MontoTotal);

            var cantidadVentas = await _context.Venta
                .Where(v => v.FechaRegistro.StartsWith(fechaActual))
                .CountAsync();

            return new { totalMes, cantidadVentas };
        }

        // GET: api/Venta/productos-mas-vendidos
        [HttpGet("productos-mas-vendidos")]
        public async Task<ActionResult<IEnumerable<object>>> GetProductosMasVendidos(int cantidad = 10)
        {
            var productosMasVendidos = await _context.Detalle_Venta
                .Include(dv => dv.oProducto)
                .GroupBy(dv => new { dv.IdProducto, dv.oProducto.Nombre })
                .Select(g => new
                {
                    IdProducto = g.Key.IdProducto,
                    NombreProducto = g.Key.Nombre,
                    CantidadVendida = g.Sum(dv => dv.Cantidad),
                    TotalVentas = g.Sum(dv => dv.SubTotal)
                })
                .OrderByDescending(x => x.CantidadVendida)
                .Take(cantidad)
                .ToListAsync();

            return productosMasVendidos.Cast<object>().ToList();
        }
    }
}