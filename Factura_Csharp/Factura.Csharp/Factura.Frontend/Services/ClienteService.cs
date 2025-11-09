using System.Net.Http.Json;
using Factura.Frontend.Models;

namespace Factura.Frontend.Services
{
    public class ClienteService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "api/Clientes";

        public ClienteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Cliente>> GetClientesAsync()
        {
            try
            {
                var clientes = await _httpClient.GetFromJsonAsync<List<Cliente>>(ApiUrl);
                return clientes ?? new List<Cliente>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener clientes: {ex.Message}");
                return new List<Cliente>();
            }
        }

        public async Task<Cliente?> GetClienteAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Cliente>($"{ApiUrl}/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener cliente: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> CreateClienteAsync(Cliente cliente)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, cliente);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear cliente: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateClienteAsync(int id, Cliente cliente)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", cliente);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar cliente: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteClienteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar cliente: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Cliente>> SearchClientesAsync(string? nombre = null, string? email = null)
        {
            try
            {
                var query = new List<string>();
                if (!string.IsNullOrEmpty(nombre))
                    query.Add($"nombre={Uri.EscapeDataString(nombre)}");
                if (!string.IsNullOrEmpty(email))
                    query.Add($"email={Uri.EscapeDataString(email)}");

                var queryString = query.Count > 0 ? "?" + string.Join("&", query) : "";
                var clientes = await _httpClient.GetFromJsonAsync<List<Cliente>>($"{ApiUrl}/search{queryString}");
                return clientes ?? new List<Cliente>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al buscar clientes: {ex.Message}");
                return new List<Cliente>();
            }
        }
    }
}