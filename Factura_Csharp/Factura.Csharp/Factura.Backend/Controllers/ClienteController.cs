using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Factura.Backend.Data;
using Factura.Backend.Models;

namespace Factura.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ClientesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            try
            {
                var clientes = await _context.Clientes.ToListAsync();
                return Ok(clientes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener clientes", error = ex.Message });
            }
        }

        // GET: api/Clientes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetCliente(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);

                if (cliente == null)
                {
                    return NotFound(new { message = "Cliente no encontrado" });
                }

                return Ok(cliente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener el cliente", error = ex.Message });
            }
        }

        // POST: api/Clientes
        [HttpPost]
        public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verificar si el email ya existe
                var existeEmail = await _context.Clientes
                    .AnyAsync(c => c.Email == cliente.Email);

                if (existeEmail)
                {
                    return BadRequest(new { message = "El email ya está registrado" });
                }

                cliente.FechaRegistro = DateTime.Now;
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear el cliente", error = ex.Message });
            }
        }

        // PUT: api/Clientes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCliente(int id, Cliente cliente)
        {
            try
            {
                if (id != cliente.Id)
                {
                    return BadRequest(new { message = "El ID no coincide" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verificar si el cliente existe
                var clienteExistente = await _context.Clientes.FindAsync(id);
                if (clienteExistente == null)
                {
                    return NotFound(new { message = "Cliente no encontrado" });
                }

                // Verificar si el email ya existe en otro cliente
                var existeEmail = await _context.Clientes
                    .AnyAsync(c => c.Email == cliente.Email && c.Id != id);

                if (existeEmail)
                {
                    return BadRequest(new { message = "El email ya está registrado por otro cliente" });
                }

                // Actualizar propiedades
                clienteExistente.Nombre = cliente.Nombre;
                clienteExistente.Email = cliente.Email;
                clienteExistente.Telefono = cliente.Telefono;
                clienteExistente.Direccion = cliente.Direccion;
                clienteExistente.Ciudad = cliente.Ciudad;
                clienteExistente.Pais = cliente.Pais;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Cliente actualizado exitosamente", cliente = clienteExistente });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClienteExists(id))
                {
                    return NotFound(new { message = "Cliente no encontrado" });
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el cliente", error = ex.Message });
            }
        }

        // DELETE: api/Clientes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);

                if (cliente == null)
                {
                    return NotFound(new { message = "Cliente no encontrado" });
                }

                // Verificar si el cliente tiene facturas asociadas
                var tieneFacturas = await _context.Facturas.AnyAsync(f => f.ClienteId == id);

                if (tieneFacturas)
                {
                    return BadRequest(new { message = "No se puede eliminar el cliente porque tiene facturas asociadas" });
                }

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Cliente eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar el cliente", error = ex.Message });
            }
        }

        // GET: api/Clientes/search?nombre=juan
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Cliente>>> SearchClientes([FromQuery] string? nombre, [FromQuery] string? email)
        {
            try
            {
                var query = _context.Clientes.AsQueryable();

                if (!string.IsNullOrEmpty(nombre))
                {
                    query = query.Where(c => c.Nombre.Contains(nombre));
                }

                if (!string.IsNullOrEmpty(email))
                {
                    query = query.Where(c => c.Email.Contains(email));
                }

                var clientes = await query.ToListAsync();
                return Ok(clientes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al buscar clientes", error = ex.Message });
            }
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}