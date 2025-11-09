using System.Net.Http.Json;
using Factura.Frontend.Models;

namespace Factura.Frontend.Services
{
    public class ProductoService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "api/Productos";

        public ProductoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            try
            {
                var productos = await _httpClient.GetFromJsonAsync<List<Producto>>(ApiUrl);
                return productos ?? new List<Producto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener productos: {ex.Message}");
                return new List<Producto>();
            }
        }

        public async Task<List<Producto>> GetProductosActivosAsync()
        {
            try
            {
                var productos = await _httpClient.GetFromJsonAsync<List<Producto>>($"{ApiUrl}/activos");
                return productos ?? new List<Producto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener productos activos: {ex.Message}");
                return new List<Producto>();
            }
        }

        public async Task<Producto?> GetProductoAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Producto>($"{ApiUrl}/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener producto: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> CreateProductoAsync(Producto producto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, producto);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear producto: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateProductoAsync(int id, Producto producto)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", producto);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar producto: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteProductoAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar producto: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ActualizarStockAsync(int id, int cantidad)
        {
            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"{ApiUrl}/{id}/stock", cantidad);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar stock: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Producto>> SearchProductosAsync(string? nombre = null, string? categoria = null, bool? activo = null)
        {
            try
            {
                var query = new List<string>();
                if (!string.IsNullOrEmpty(nombre))
                    query.Add($"nombre={Uri.EscapeDataString(nombre)}");
                if (!string.IsNullOrEmpty(categoria))
                    query.Add($"categoria={Uri.EscapeDataString(categoria)}");
                if (activo.HasValue)
                    query.Add($"activo={activo.Value}");

                var queryString = query.Count > 0 ? "?" + string.Join("&", query) : "";
                var productos = await _httpClient.GetFromJsonAsync<List<Producto>>($"{ApiUrl}/search{queryString}");
                return productos ?? new List<Producto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al buscar productos: {ex.Message}");
                return new List<Producto>();
            }
        }

        public async Task<List<string>> GetCategoriasAsync()
        {
            try
            {
                var categorias = await _httpClient.GetFromJsonAsync<List<string>>($"{ApiUrl}/categorias");
                return categorias ?? new List<string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener categorías: {ex.Message}");
                return new List<string>();
            }
        }
    }
}