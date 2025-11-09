namespace Factura.Frontend.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; } = string.Empty;
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }
        public string? Observaciones { get; set; }
        public string Estado { get; set; } = "Pendiente";

        // Relaciones
        public Cliente? Cliente { get; set; }
        public List<DetalleFactura>? DetallesFactura { get; set; }
    }
}