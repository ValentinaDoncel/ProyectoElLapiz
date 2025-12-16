using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Data;
using ElLapiz.Models;

namespace ElLapiz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ConeccionContext _context;

        public ClienteController(ConeccionContext context)
        {
            _context = context;
        }

        // GET: api/Cliente
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            return await _context.Cliente
                .Where(c => c.Estado == true)
                .ToListAsync();
        }

        // GET: api/Cliente/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            var cliente = await _context.Cliente.FindAsync(id);

            if (cliente == null)
            {
                return NotFound(new { mensaje = "Cliente no encontrado" });
            }

            return cliente;
        }

        // GET: api/Cliente/documento/12345678
        [HttpGet("documento/{documento}")]
        public async Task<ActionResult<Cliente>> GetClientePorDocumento(string documento)
        {
            var cliente = await _context.Cliente
                .FirstOrDefaultAsync(c => c.Documento == documento && c.Estado == true);

            if (cliente == null)
            {
                return NotFound(new { mensaje = "Cliente no encontrado" });
            }

            return cliente;
        }

        // GET: api/Cliente/buscar?termino=juan
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Cliente>>> BuscarClientes(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return BadRequest(new { mensaje = "Debe proporcionar un término de búsqueda" });
            }

            var clientes = await _context.Cliente
                .Where(c => c.Estado == true &&
                    (c.NombreCompleto.Contains(termino) ||
                     c.Documento.Contains(termino) ||
                     c.Email.Contains(termino)))
                .ToListAsync();

            return clientes;
        }

        // POST: api/Cliente
        [HttpPost]
        public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el documento no esté duplicado
            var documentoExiste = await _context.Cliente
                .AnyAsync(c => c.Documento == cliente.Documento);

            if (documentoExiste)
            {
                return BadRequest(new { mensaje = "Ya existe un cliente con este documento" });
            }

            // Verificar que el email no esté duplicado
            if (!string.IsNullOrEmpty(cliente.Email))
            {
                var emailExiste = await _context.Cliente
                    .AnyAsync(c => c.Email == cliente.Email);

                if (emailExiste)
                {
                    return BadRequest(new { mensaje = "Ya existe un cliente con este email" });
                }
            }

            cliente.FechaRegistro = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            cliente.Estado = true;

            _context.Cliente.Add(cliente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCliente),
                new { id = cliente.IdCliente }, cliente);
        }

        // PUT: api/Cliente/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCliente(int id, Cliente cliente)
        {
            if (id != cliente.IdCliente)
            {
                return BadRequest(new { mensaje = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el documento no esté duplicado en otro cliente
            var documentoExiste = await _context.Cliente
                .AnyAsync(c => c.Documento == cliente.Documento && c.IdCliente != id);

            if (documentoExiste)
            {
                return BadRequest(new { mensaje = "Ya existe otro cliente con este documento" });
            }

            // Verificar que el email no esté duplicado en otro cliente
            if (!string.IsNullOrEmpty(cliente.Email))
            {
                var emailExiste = await _context.Cliente
                    .AnyAsync(c => c.Email == cliente.Email && c.IdCliente != id);

                if (emailExiste)
                {
                    return BadRequest(new { mensaje = "Ya existe otro cliente con este email" });
                }
            }

            _context.Entry(cliente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClienteExists(id))
                {
                    return NotFound(new { mensaje = "Cliente no encontrado" });
                }
                throw;
            }

            return Ok(new { mensaje = "Cliente actualizado correctamente" });
        }

        // DELETE: api/Cliente/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _context.Cliente.FindAsync(id);

            if (cliente == null)
            {
                return NotFound(new { mensaje = "Cliente no encontrado" });
            }

            // Eliminación lógica
            cliente.Estado = false;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Cliente eliminado correctamente" });
        }

        private bool ClienteExists(int id)
        {
            return _context.Cliente.Any(e => e.IdCliente == id);
        }
    }
}
