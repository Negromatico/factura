using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Factura.Backend.Data;
using Factura.Backend.Models;

namespace Factura.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FacturasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Facturas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Models.Factura>>> GetFacturas()
        {
            try
            {
                var facturas = await _context.Facturas
                    .Include(f => f.Cliente)
                    .Include(f => f.DetallesFactura!)
                        .ThenInclude(df => df.Producto)
                    .OrderByDescending(f => f.Fecha)
                    .ToListAsync();

                return Ok(facturas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener facturas", error = ex.Message });
            }
        }

        // GET: api/Facturas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Models.Factura>> GetFactura(int id)
        {
            try
            {
                var factura = await _context.Facturas
                    .Include(f => f.Cliente)
                    .Include(f => f.DetallesFactura!)
                        .ThenInclude(df => df.Producto)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (factura == null)
                {
                    return NotFound(new { message = "Factura no encontrada" });
                }

                return Ok(factura);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener la factura", error = ex.Message });
            }
        }

        // GET: api/Facturas/cliente/5
        [HttpGet("cliente/{clienteId}")]
        public async Task<ActionResult<IEnumerable<Models.Factura>>> GetFacturasByCliente(int clienteId)
        {
            try
            {
                var facturas = await _context.Facturas
                    .Include(f => f.Cliente)
                    .Include(f => f.DetallesFactura!)
                        .ThenInclude(df => df.Producto)
                    .Where(f => f.ClienteId == clienteId)
                    .OrderByDescending(f => f.Fecha)
                    .ToListAsync();

                return Ok(facturas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener facturas del cliente", error = ex.Message });
            }
        }

        // POST: api/Facturas
        [HttpPost]
        public async Task<ActionResult<Models.Factura>> PostFactura(Models.Factura factura)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verificar que el cliente existe
                var clienteExiste = await _context.Clientes.AnyAsync(c => c.Id == factura.ClienteId);
                if (!clienteExiste)
                {
                    return BadRequest(new { message = "El cliente no existe" });
                }

                // Verificar que tenga detalles
                if (factura.DetallesFactura == null || !factura.DetallesFactura.Any())
                {
                    return BadRequest(new { message = "La factura debe tener al menos un detalle" });
                }

                // Generar número de factura automático
                var ultimaFactura = await _context.Facturas
                    .OrderByDescending(f => f.Id)
                    .FirstOrDefaultAsync();

                int numeroConsecutivo = (ultimaFactura?.Id ?? 0) + 1;
                factura.NumeroFactura = $"FAC-{DateTime.Now:yyyyMMdd}-{numeroConsecutivo:D6}";
                factura.Fecha = DateTime.Now;

                // Calcular totales y validar stock
                decimal subtotal = 0;
                foreach (var detalle in factura.DetallesFactura)
                {
                    // Verificar que el producto existe
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto == null)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = $"El producto con ID {detalle.ProductoId} no existe" });
                    }

                    // Verificar stock disponible
                    if (producto.Stock < detalle.Cantidad)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = $"Stock insuficiente para el producto {producto.Nombre}. Stock disponible: {producto.Stock}" });
                    }

                    // Calcular subtotal y total del detalle
                    detalle.PrecioUnitario = producto.Precio;
                    detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;
                    detalle.Total = detalle.Subtotal; // Aquí puedes agregar descuentos si es necesario

                    subtotal += detalle.Subtotal;

                    // Descontar del stock
                    producto.Stock -= detalle.Cantidad;
                }

                // Calcular totales de la factura
                factura.Subtotal = subtotal;
                factura.Impuesto = subtotal * 0.19m; // IVA del 19%
                factura.Total = factura.Subtotal + factura.Impuesto;
                factura.Estado = "Pendiente";

                _context.Facturas.Add(factura);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Recargar la factura con todas las relaciones
                var facturaCreada = await _context.Facturas
                    .Include(f => f.Cliente)
                    .Include(f => f.DetallesFactura!)
                        .ThenInclude(df => df.Producto)
                    .FirstOrDefaultAsync(f => f.Id == factura.Id);

                return CreatedAtAction(nameof(GetFactura), new { id = factura.Id }, facturaCreada);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Error al crear la factura", error = ex.Message });
            }
        }

        // PUT: api/Facturas/5/estado
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> ActualizarEstado(int id, [FromBody] string estado)
        {
            try
            {
                var factura = await _context.Facturas.FindAsync(id);

                if (factura == null)
                {
                    return NotFound(new { message = "Factura no encontrada" });
                }

                var estadosValidos = new[] { "Pendiente", "Pagada", "Anulada" };
                if (!estadosValidos.Contains(estado))
                {
                    return BadRequest(new { message = "Estado inválido. Use: Pendiente, Pagada o Anulada" });
                }

                // Si se anula la factura, devolver el stock
                if (estado == "Anulada" && factura.Estado != "Anulada")
                {
                    var detalles = await _context.DetallesFactura
                        .Where(df => df.FacturaId == id)
                        .ToListAsync();

                    foreach (var detalle in detalles)
                    {
                        var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                        if (producto != null)
                        {
                            producto.Stock += detalle.Cantidad;
                        }
                    }
                }

                factura.Estado = estado;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Estado actualizado exitosamente", factura });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el estado", error = ex.Message });
            }
        }

        // DELETE: api/Facturas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFactura(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var factura = await _context.Facturas
                    .Include(f => f.DetallesFactura!)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (factura == null)
                {
                    return NotFound(new { message = "Factura no encontrada" });
                }

                // Solo se pueden eliminar facturas en estado Pendiente
                if (factura.Estado != "Pendiente")
                {
                    return BadRequest(new { message = "Solo se pueden eliminar facturas en estado Pendiente" });
                }

                // Devolver el stock de los productos
                foreach (var detalle in factura.DetallesFactura!)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                    if (producto != null)
                    {
                        producto.Stock += detalle.Cantidad;
                    }
                }

                _context.Facturas.Remove(factura);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Factura eliminada exitosamente" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Error al eliminar la factura", error = ex.Message });
            }
        }

        // GET: api/Facturas/search?fechaInicio=2024-01-01&fechaFin=2024-12-31&estado=Pagada
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Models.Factura>>> SearchFacturas(
            [FromQuery] DateTime? fechaInicio,
            [FromQuery] DateTime? fechaFin,
            [FromQuery] string? estado,
            [FromQuery] int? clienteId)
        {
            try
            {
                var query = _context.Facturas
                    .Include(f => f.Cliente)
                    .Include(f => f.DetallesFactura!)
                        .ThenInclude(df => df.Producto)
                    .AsQueryable();

                if (fechaInicio.HasValue)
                {
                    query = query.Where(f => f.Fecha >= fechaInicio.Value);
                }

                if (fechaFin.HasValue)
                {
                    query = query.Where(f => f.Fecha <= fechaFin.Value);
                }

                if (!string.IsNullOrEmpty(estado))
                {
                    query = query.Where(f => f.Estado == estado);
                }

                if (clienteId.HasValue)
                {
                    query = query.Where(f => f.ClienteId == clienteId.Value);
                }

                var facturas = await query.OrderByDescending(f => f.Fecha).ToListAsync();
                return Ok(facturas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al buscar facturas", error = ex.Message });
            }
        }

        // GET: api/Facturas/estadisticas
        [HttpGet("estadisticas")]
        public async Task<ActionResult> GetEstadisticas()
        {
            try
            {
                var totalFacturas = await _context.Facturas.CountAsync();
                var totalPagadas = await _context.Facturas.CountAsync(f => f.Estado == "Pagada");
                var totalPendientes = await _context.Facturas.CountAsync(f => f.Estado == "Pendiente");
                var totalAnuladas = await _context.Facturas.CountAsync(f => f.Estado == "Anulada");

                var montoTotal = await _context.Facturas
                    .Where(f => f.Estado == "Pagada")
                    .SumAsync(f => f.Total);

                var montoPendiente = await _context.Facturas
                    .Where(f => f.Estado == "Pendiente")
                    .SumAsync(f => f.Total);

                return Ok(new
                {
                    totalFacturas,
                    totalPagadas,
                    totalPendientes,
                    totalAnuladas,
                    montoTotal,
                    montoPendiente
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener estadísticas", error = ex.Message });
            }
        }
    }
}