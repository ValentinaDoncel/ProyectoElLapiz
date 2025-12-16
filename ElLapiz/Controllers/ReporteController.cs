using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReporteController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public ReporteController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Reporte/ventas?fechaInicio=2024-01-01&fechaFin=2024-12-31
        [HttpGet("ventas")]
        public async Task<ActionResult<IEnumerable<ReporteVenta>>> GetReporteVentas(string fechaInicio, string fechaFin)
        {
            if (string.IsNullOrEmpty(fechaInicio) || string.IsNullOrEmpty(fechaFin))
            {
                return BadRequest(new { mensaje = "Debe proporcionar fechas de inicio y fin" });
            }

            var reporteVentas = await _context.Venta
                .Include(v => v.oUsuario)
                .Include(v => v.oDetalle_Venta)
                    .ThenInclude(dv => dv.oProducto)
                        .ThenInclude(p => p.oCategoria)
                .Where(v => string.Compare(v.FechaRegistro, fechaInicio) >= 0 &&
                           string.Compare(v.FechaRegistro, fechaFin) <= 0)
                .SelectMany(v => v.oDetalle_Venta.Select(dv => new ReporteVenta
                {
                    IdReporteVenta = v.IdVenta,
                    FechaRegistro = v.FechaRegistro,
                    TipoDocumento = v.TipoDocumento,
                    NumeroDocumento = v.NumeroDocumento,
                    MontoTotal = v.MontoTotal.ToString("F2"),
                    UsuarioRegistro = v.oUsuario.Nombre,
                    DocumentoCliente = v.DocumentoCliente,
                    NombreCliente = v.NombreCliente,
                    CodigoProducto = dv.oProducto.Codigo,
                    NombreProducto = dv.oProducto.Nombre,
                    Categoria = dv.oProducto.oCategoria.Descripcion,
                    PrecioVenta = dv.PrecioVenta.ToString("F2"),
                    Cantidad = dv.Cantidad.ToString(),
                    SubTotal = dv.SubTotal.ToString("F2")
                }))
                .ToListAsync();

            return reporteVentas;
        }

        // GET: api/Reporte/compras?fechaInicio=2024-01-01&fechaFin=2024-12-31
        [HttpGet("compras")]
        public async Task<ActionResult<IEnumerable<ReporteCompra>>> GetReporteCompras(string fechaInicio, string fechaFin)
        {
            if (string.IsNullOrEmpty(fechaInicio) || string.IsNullOrEmpty(fechaFin))
            {
                return BadRequest(new { mensaje = "Debe proporcionar fechas de inicio y fin" });
            }

            var reporteCompras = await _context.Compra
                .Include(c => c.oUsuario)
                .Include(c => c.oProveedor)
                .Include(c => c.oDetalleCompra)
                    .ThenInclude(dc => dc.oProducto)
                        .ThenInclude(p => p.oCategoria)
                .Where(c => string.Compare(c.FechaRegistro, fechaInicio) >= 0 &&
                           string.Compare(c.FechaRegistro, fechaFin) <= 0)
                .SelectMany(c => c.oDetalleCompra.Select(dc => new ReporteCompra
                {
                    IdReporteCompra = c.IdCompra,
                    FechaRegistro = c.FechaRegistro,
                    TipoDocumento = c.TipoDocumento,
                    NumeroDocumento = c.NumeroDocumento,
                    MontoTotal = c.MontoTotal.ToString("F2"),
                    UsuarioRegistro = c.oUsuario.Nombre,
                    DocumentoProveedor = c.oProveedor.Documento,
                    RazonSocial = c.oProveedor.RazonSocial,
                    CodigoProducto = dc.oProducto.Codigo,
                    NombreProducto = dc.oProducto.Nombre,
                    Categoria = dc.oProducto.oCategoria.Descripcion,
                    PrecioCompra = dc.PrecioCompra.ToString("F2"),
                    PrecioVenta = dc.PrecioVenta.ToString("F2"),
                    Cantidad = dc.Cantidad.ToString(),
                    SubTotal = dc.MontoTotal.ToString("F2")
                }))
                .ToListAsync();

            return reporteCompras;
        }

        // GET: api/Reporte/dashboard
        [HttpGet("dashboard")]
        public async Task<ActionResult<object>> GetDashboard()
        {
            var fechaActual = DateTime.Now.ToString("yyyy-MM");

            // Total de ventas del mes
            var totalVentasMes = await _context.Venta
                .Where(v => v.FechaRegistro.StartsWith(fechaActual))
                .SumAsync(v => (decimal?)v.MontoTotal) ?? 0;

            var cantidadVentasMes = await _context.Venta
                .Where(v => v.FechaRegistro.StartsWith(fechaActual))
                .CountAsync();

            // Total de compras del mes
            var totalComprasMes = await _context.Compra
                .Where(c => c.FechaRegistro.StartsWith(fechaActual))
                .SumAsync(c => (decimal?)c.MontoTotal) ?? 0;

            var cantidadComprasMes = await _context.Compra
                .Where(c => c.FechaRegistro.StartsWith(fechaActual))
                .CountAsync();

            // Productos con stock bajo (menos de 10 unidades)
            var productosStockBajo = await _context.Producto
                .Where(p => p.Stock < 10 && p.Estado == true)
                .Select(p => new
                {
                    p.IdProducto,
                    p.Codigo,
                    p.Nombre,
                    p.Stock
                })
                .OrderBy(p => p.Stock)
                .Take(10)
                .ToListAsync();

            // Productos más vendidos del mes
            var productosMasVendidos = await _context.Detalle_Venta
                .Include(dv => dv.oVenta)
                .Include(dv => dv.oProducto)
                .Where(dv => dv.oVenta.FechaRegistro.StartsWith(fechaActual))
                .GroupBy(dv => new { dv.IdProducto, dv.oProducto.Nombre })
                .Select(g => new
                {
                    IdProducto = g.Key.IdProducto,
                    NombreProducto = g.Key.Nombre,
                    CantidadVendida = g.Sum(dv => dv.Cantidad),
                    TotalVentas = g.Sum(dv => dv.SubTotal)
                })
                .OrderByDescending(x => x.CantidadVendida)
                .Take(5)
                .ToListAsync();

            // Total de clientes activos
            var totalClientes = await _context.Cliente
                .Where(c => c.Estado == true)
                .CountAsync();

            // Total de productos activos
            var totalProductos = await _context.Producto
                .Where(p => p.Estado == true)
                .CountAsync();

            return new
            {
                ventasMes = new
                {
                    total = totalVentasMes,
                    cantidad = cantidadVentasMes
                },
                comprasMes = new
                {
                    total = totalComprasMes,
                    cantidad = cantidadComprasMes
                },
                utilidadEstimada = totalVentasMes - totalComprasMes,
                productosStockBajo,
                productosMasVendidos,
                totalClientes,
                totalProductos
            };
        }

        // GET: api/Reporte/ventas-por-categoria?fechaInicio=2024-01-01&fechaFin=2024-12-31
        [HttpGet("ventas-por-categoria")]
        public async Task<ActionResult<IEnumerable<object>>> GetVentasPorCategoria(string fechaInicio, string fechaFin)
        {
            if (string.IsNullOrEmpty(fechaInicio) || string.IsNullOrEmpty(fechaFin))
            {
                return BadRequest(new { mensaje = "Debe proporcionar fechas de inicio y fin" });
            }

            var ventasPorCategoria = await _context.Detalle_Venta
                .Include(dv => dv.oVenta)
                .Include(dv => dv.oProducto)
                    .ThenInclude(p => p.oCategoria)
                .Where(dv => string.Compare(dv.oVenta.FechaRegistro, fechaInicio) >= 0 &&
                            string.Compare(dv.oVenta.FechaRegistro, fechaFin) <= 0)
                .GroupBy(dv => dv.oProducto.oCategoria.Descripcion)
                .Select(g => new
                {
                    Categoria = g.Key,
                    CantidadProductosVendidos = g.Sum(dv => dv.Cantidad),
                    TotalVentas = g.Sum(dv => dv.SubTotal)
                })
                .OrderByDescending(x => x.TotalVentas)
                .ToListAsync();

            return ventasPorCategoria.Cast<object>().ToList();
        }

        // GET: api/Reporte/ventas-mensuales?año=2024
        [HttpGet("ventas-mensuales")]
        public async Task<ActionResult<IEnumerable<object>>> GetVentasMensuales(int año)
        {
            var ventasMensuales = new List<object>();

            for (int mes = 1; mes <= 12; mes++)
            {
                var fechaMes = $"{año}-{mes:D2}";

                var totalMes = await _context.Venta
                    .Where(v => v.FechaRegistro.StartsWith(fechaMes))
                    .SumAsync(v => (decimal?)v.MontoTotal) ?? 0;

                var cantidadMes = await _context.Venta
                    .Where(v => v.FechaRegistro.StartsWith(fechaMes))
                    .CountAsync();

                ventasMensuales.Add(new
                {
                    mes,
                    nombreMes = new DateTime(año, mes, 1).ToString("MMMM"),
                    total = totalMes,
                    cantidad = cantidadMes
                });
            }

            return ventasMensuales;
        }

        // GET: api/Reporte/compras-mensuales?año=2024
        [HttpGet("compras-mensuales")]
        public async Task<ActionResult<IEnumerable<object>>> GetComprasMensuales(int año)
        {
            var comprasMensuales = new List<object>();

            for (int mes = 1; mes <= 12; mes++)
            {
                var fechaMes = $"{año}-{mes:D2}";

                var totalMes = await _context.Compra
                    .Where(c => c.FechaRegistro.StartsWith(fechaMes))
                    .SumAsync(c => (decimal?)c.MontoTotal) ?? 0;

                var cantidadMes = await _context.Compra
                    .Where(c => c.FechaRegistro.StartsWith(fechaMes))
                    .CountAsync();

                comprasMensuales.Add(new
                {
                    mes,
                    nombreMes = new DateTime(año, mes, 1).ToString("MMMM"),
                    total = totalMes,
                    cantidad = cantidadMes
                });
            }

            return comprasMensuales;
        }
    }
}
