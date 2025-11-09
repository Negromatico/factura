using Microsoft.AspNetCore.Components;
using Factura.Frontend.Models;
using Factura.Frontend.Services;

namespace Factura.Frontend.Pages.Productos
{
    public partial class ProductoForm
    {
        [Parameter] public int? Id { get; set; }

        [Inject] private ProductoService ProductoService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private Producto producto = new();
        private bool loading = true;
        private bool guardando = false;
        private string mensajeError = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            if (Id.HasValue)
            {
                await CargarProducto();
            }
            else
            {
                loading = false;
            }
        }

        private async Task CargarProducto()
        {
            loading = true;
            var productoCargado = await ProductoService.GetProductoAsync(Id!.Value);

            if (productoCargado != null)
            {
                producto = productoCargado;
            }
            else
            {
                mensajeError = "Producto no encontrado";
            }

            loading = false;
        }

        private async Task GuardarProducto()
        {
            guardando = true;
            mensajeError = string.Empty;

            bool resultado;

            if (Id.HasValue)
            {
                resultado = await ProductoService.UpdateProductoAsync(Id.Value, producto);
            }
            else
            {
                resultado = await ProductoService.CreateProductoAsync(producto);
            }

            guardando = false;

            if (resultado)
            {
                Navigation.NavigateTo("/productos");
            }
            else
            {
                mensajeError = "Error al guardar el producto. Verifique que el nombre no esté duplicado.";
            }
        }

        private void Cancelar()
        {
            Navigation.NavigateTo("/productos");
        }
    }
}