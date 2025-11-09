using Microsoft.AspNetCore.Components;
using Factura.Frontend.Models;
using Factura.Frontend.Services;

namespace Factura.Frontend.Pages.Clientes
{
    public partial class ClienteForm
    {
        [Parameter] public int? Id { get; set; }

        [Inject] private ClienteService ClienteService { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private Cliente cliente = new();
        private bool loading = true;
        private bool guardando = false;
        private string mensajeError = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            if (Id.HasValue)
            {
                await CargarCliente();
            }
            else
            {
                loading = false;
            }
        }

        private async Task CargarCliente()
        {
            loading = true;
            var clienteCargado = await ClienteService.GetClienteAsync(Id!.Value);

            if (clienteCargado != null)
            {
                cliente = clienteCargado;
            }
            else
            {
                mensajeError = "Cliente no encontrado";
            }

            loading = false;
        }

        private async Task GuardarCliente()
        {
            guardando = true;
            mensajeError = string.Empty;

            bool resultado;

            if (Id.HasValue)
            {
                resultado = await ClienteService.UpdateClienteAsync(Id.Value, cliente);
            }
            else
            {
                resultado = await ClienteService.CreateClienteAsync(cliente);
            }

            guardando = false;

            if (resultado)
            {
                Navigation.NavigateTo("/clientes");
            }
            else
            {
                mensajeError = "Error al guardar el cliente. Verifique que el email no esté duplicado.";
            }
        }

        private void Cancelar()
        {
            Navigation.NavigateTo("/clientes");
        }
    }
}