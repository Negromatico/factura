using Microsoft.AspNetCore.Components;
using Factura.Frontend.Models;
using Factura.Frontend.Services;

namespace Factura.Frontend.Pages.Productos
{
    public partial class ProductosIndex
    {
        [Inject] private ProductoService ProductoService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private List<Producto> productos = new();
        private bool loading = true;

        protected override async Task OnInitializedAsync()
        {
            await CargarProductos();
        }

        private async Task CargarProductos()
        {
            loading = true;
            productos = await ProductoService.GetProductosAsync();
            loading = false;
        }

        private void NuevoProducto()
        {
            Navigation.NavigateTo("/productos/crear");
        }

        private void EditarProducto(int id)
        {
            Navigation.NavigateTo($"/productos/editar/{id}");
        }

        private async Task EliminarProducto(int id)
        {
            if (confirm("¿Está seguro de eliminar este producto?"))
            {
                var resultado = await ProductoService.DeleteProductoAsync(id);
                if (resultado)
                {
                    await CargarProductos();
                }
                else
                {
                    Console.WriteLine("Error al eliminar el producto. Puede que esté asociado a facturas.");
                }
            }
        }

        private bool confirm(string mensaje)
        {
            // En producción, usar JSInterop para window.confirm
            return true;
        }
    }
}