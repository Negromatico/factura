using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Factura.Backend.Data;
using Factura.Backend.Models;

namespace Factura.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            try
            {
                var productos = await _context.Productos.ToListAsync();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener productos", error = ex.Message });
            }
        }

        // GET: api/Productos/activos
        [HttpGet("activos")]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductosActivos()
        {
            try
            {
                var productos = await _context.Productos
                    .Where(p => p.Activo && p.Stock > 0)
                    .ToListAsync();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener productos activos", error = ex.Message });
            }
        }

        // GET: api/Productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);

                if (producto == null)
                {
                    return NotFound(new { message = "Producto no encontrado" });
                }

                return Ok(producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener el producto", error = ex.Message });
            }
        }

        // POST: api/Productos
        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verificar si el nombre ya existe
                var existeNombre = await _context.Productos
                    .AnyAsync(p => p.Nombre == producto.Nombre);

                if (existeNombre)
                {
                    return BadRequest(new { message = "Ya existe un producto con ese nombre" });
                }

                producto.FechaCreacion = DateTime.Now;
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear el producto", error = ex.Message });
            }
        }

        // PUT: api/Productos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, Producto producto)
        {
            try
            {
                if (id != producto.Id)
                {
                    return BadRequest(new { message = "El ID no coincide" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verificar si el producto existe
                var productoExistente = await _context.Productos.FindAsync(id);
                if (productoExistente == null)
                {
                    return NotFound(new { message = "Producto no encontrado" });
                }

                // Verificar si el nombre ya existe en otro producto
                var existeNombre = await _context.Productos
                    .AnyAsync(p => p.Nombre == producto.Nombre && p.Id != id);

                if (existeNombre)
                {
                    return BadRequest(new { message = "Ya existe otro producto con ese nombre" });
                }

                // Actualizar propiedades
                productoExistente.Nombre = producto.Nombre;
                productoExistente.Descripcion = producto.Descripcion;
                productoExistente.Precio = producto.Precio;
                productoExistente.Stock = producto.Stock;
                productoExistente.Categoria = producto.Categoria;
                productoExistente.Activo = producto.Activo;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Producto actualizado exitosamente", producto = productoExistente });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(id))
                {
                    return NotFound(new { message = "Producto no encontrado" });
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el producto", error = ex.Message });
            }
        }

        // DELETE: api/Productos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);

                if (producto == null)
                {
                    return NotFound(new { message = "Producto no encontrado" });
                }

                // Verificar si el producto tiene detalles de factura asociados
                var tieneDetalles = await _context.DetallesFactura.AnyAsync(df => df.ProductoId == id);

                if (tieneDetalles)
                {
                    return BadRequest(new { message = "No se puede eliminar el producto porque está asociado a facturas" });
                }

                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Producto eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar el producto", error = ex.Message });
            }
        }

        // PATCH: api/Productos/5/stock
        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> ActualizarStock(int id, [FromBody] int cantidad)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);

                if (producto == null)
                {
                    return NotFound(new { message = "Producto no encontrado" });
                }

                if (producto.Stock + cantidad < 0)
                {
                    return BadRequest(new { message = "Stock insuficiente" });
                }

                producto.Stock += cantidad;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Stock actualizado exitosamente", stock = producto.Stock });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el stock", error = ex.Message });
            }
        }

        // GET: api/Productos/search?nombre=laptop&categoria=tecnologia
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Producto>>> SearchProductos(
            [FromQuery] string? nombre,
            [FromQuery] string? categoria,
            [FromQuery] bool? activo)
        {
            try
            {
                var query = _context.Productos.AsQueryable();

                if (!string.IsNullOrEmpty(nombre))
                {
                    query = query.Where(p => p.Nombre.Contains(nombre));
                }

                if (!string.IsNullOrEmpty(categoria))
                {
                    query = query.Where(p => p.Categoria != null && p.Categoria.Contains(categoria));
                }

                if (activo.HasValue)
                {
                    query = query.Where(p => p.Activo == activo.Value);
                }

                var productos = await query.ToListAsync();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al buscar productos", error = ex.Message });
            }
        }

        // GET: api/Productos/categorias
        [HttpGet("categorias")]
        public async Task<ActionResult<IEnumerable<string>>> GetCategorias()
        {
            try
            {
                var categorias = await _context.Productos
                    .Where(p => p.Categoria != null)
                    .Select(p => p.Categoria)
                    .Distinct()
                    .ToListAsync();

                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener categorías", error = ex.Message });
            }
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.Id == id);
        }
    }
}