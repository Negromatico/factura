using Microsoft.AspNetCore.Components;
using Factura.Frontend.Models;
using Factura.Frontend.Services;

namespace Factura.Frontend.Pages.Clientes
{
    public partial class ClientesIndex
    {
        [Inject] private ClienteService ClienteService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private List<Cliente> clientes = new();
        private bool loading = true;

        protected override async Task OnInitializedAsync()
        {
            await CargarClientes();
        }

        private async Task CargarClientes()
        {
            loading = true;
            clientes = await ClienteService.GetClientesAsync();
            loading = false;
        }

        private void NuevoCliente()
        {
            Navigation.NavigateTo("/clientes/crear");
        }

        private void EditarCliente(int id)
        {
            Navigation.NavigateTo($"/clientes/editar/{id}");
        }

        private async Task EliminarCliente(int id)
        {
            if (confirm("¿Está seguro de eliminar este cliente?"))
            {
                var resultado = await ClienteService.DeleteClienteAsync(id);
                if (resultado)
                {
                    await CargarClientes();
                }
                else
                {
                    // Mostrar mensaje de error
                    Console.WriteLine("Error al eliminar el cliente");
                }
            }
        }

        // Método auxiliar para confirmar (simplificado)
        private bool confirm(string mensaje)
        {
            // En producción, usar JSInterop para window.confirm
            return true;
        }
    }
}