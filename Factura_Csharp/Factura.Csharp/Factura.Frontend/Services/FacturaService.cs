using System.Net.Http.Json;
using Factura.Frontend.Models;

namespace Factura.Frontend.Services
{
    public class FacturaService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "api/Facturas";

        public FacturaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Models.Factura>> GetFacturasAsync()
        {
            try
            {
                var facturas = await _httpClient.GetFromJsonAsync<List<Models.Factura>>(ApiUrl);
                return facturas ?? new List<Models.Factura>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener facturas: {ex.Message}");
                return new List<Models.Factura>();
            }
        }

        public async Task<Models.Factura?> GetFacturaAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Models.Factura>($"{ApiUrl}/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener factura: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Models.Factura>> GetFacturasByClienteAsync(int clienteId)
        {
            try
            {
                var facturas = await _httpClient.GetFromJsonAsync<List<Models.Factura>>($"{ApiUrl}/cliente/{clienteId}");
                return facturas ?? new List<Models.Factura>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener facturas del cliente: {ex.Message}");
                return new List<Models.Factura>();
            }
        }

        public async Task<Models.Factura?> CreateFacturaAsync(Models.Factura factura)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, factura);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Models.Factura>();
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear factura: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> ActualizarEstadoAsync(int id, string estado)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}/estado", estado);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar estado: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteFacturaAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar factura: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Models.Factura>> SearchFacturasAsync(
            DateTime? fechaInicio = null,
            DateTime? fechaFin = null,
            string? estado = null,
            int? clienteId = null)
        {
            try
            {
                var query = new List<string>();
                if (fechaInicio.HasValue)
                    query.Add($"fechaInicio={fechaInicio.Value:yyyy-MM-dd}");
                if (fechaFin.HasValue)
                    query.Add($"fechaFin={fechaFin.Value:yyyy-MM-dd}");
                if (!string.IsNullOrEmpty(estado))
                    query.Add($"estado={Uri.EscapeDataString(estado)}");
                if (clienteId.HasValue)
                    query.Add($"clienteId={clienteId.Value}");

                var queryString = query.Count > 0 ? "?" + string.Join("&", query) : "";
                var facturas = await _httpClient.GetFromJsonAsync<List<Models.Factura>>($"{ApiUrl}/search{queryString}");
                return facturas ?? new List<Models.Factura>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al buscar facturas: {ex.Message}");
                return new List<Models.Factura>();
            }
        }

        public async Task<EstadisticasFacturas?> GetEstadisticasAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<EstadisticasFacturas>($"{ApiUrl}/estadisticas");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener estadísticas: {ex.Message}");
                return null;
            }
        }
    }

    // Clase auxiliar para las estadísticas
    public class EstadisticasFacturas
    {
        public int TotalFacturas { get; set; }
        public int TotalPagadas { get; set; }
        public int TotalPendientes { get; set; }
        public int TotalAnuladas { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal MontoPendiente { get; set; }
    }
}