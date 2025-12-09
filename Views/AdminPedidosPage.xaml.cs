using LogiEat.Mobile.Models;
using LogiEat.Mobile.Services;
using System.Collections.ObjectModel;

namespace LogiEat.Mobile.Views;

public partial class AdminPedidosPage : ContentPage
{
    private readonly ApiService _apiService;

    // Listas separadas para la UI
    public ObservableCollection<PedidoLecturaDto> ListaPorAtender { get; set; } = new ObservableCollection<PedidoLecturaDto>();
    public ObservableCollection<PedidoLecturaDto> ListaProcesados { get; set; } = new ObservableCollection<PedidoLecturaDto>();

    public AdminPedidosPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;

        // Vincular listas
        CvPorAtender.ItemsSource = ListaPorAtender;
        CvProcesados.ItemsSource = ListaProcesados;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarDatos();
    }

    private async Task CargarDatos()
    {
        var todos = await _apiService.ObtenerPendientes(); // La API devuelve todo lo activo

        ListaPorAtender.Clear();
        ListaProcesados.Clear();

        foreach (var p in todos)
        {
            // Lógica de separación:
            // - PENDIENTE/PAGADO -> Requiere acción (Lista 1)
            // - APROBADO/EN_CAMINO -> Ya fue gestionado (Lista 2)

            if (p.Estado == "PENDIENTE" || p.Estado == "PENDIENTE_PAGO" || p.Estado == "PAGADO")
            {
                ListaPorAtender.Add(p);
            }
            else
            {
                ListaProcesados.Add(p);
            }
        }
    }

    // --- PESTAÑAS (Cambio Visual) ---
    private void OnTabPorAtenderClicked(object sender, EventArgs e)
    {
        CvPorAtender.IsVisible = true;
        CvProcesados.IsVisible = false;

        // Estilos Botones
        BtnPorAtender.BackgroundColor = Color.FromArgb("#6f42c1");
        BtnPorAtender.TextColor = Colors.White;
        BtnProcesados.BackgroundColor = Colors.Transparent;
        BtnProcesados.TextColor = Colors.Gray;
    }

    private void OnTabProcesadosClicked(object sender, EventArgs e)
    {
        CvPorAtender.IsVisible = false;
        CvProcesados.IsVisible = true;

        // Estilos Botones
        BtnProcesados.BackgroundColor = Color.FromArgb("#28a745");
        BtnProcesados.TextColor = Colors.White;
        BtnPorAtender.BackgroundColor = Colors.Transparent;
        BtnPorAtender.TextColor = Colors.Gray;
    }

    // --- ACCIONES ---
    private async void OnAprobarClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        int id = (int)btn.CommandParameter;
        if (await _apiService.CambiarEstadoPedido(id, "APROBADO"))
            await CargarDatos(); // Recargar para que se mueva a la otra lista
    }

    private async void OnRechazarClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        int id = (int)btn.CommandParameter;
        if (await ConfirmarAccion("Rechazar"))
        {
            if (await _apiService.CambiarEstadoPedido(id, "RECHAZADO"))
                await CargarDatos();
        }
    }

    private async Task<bool> ConfirmarAccion(string accion)
    {
        return await DisplayAlert("Confirmar", $"¿Estás seguro de {accion} este pedido?", "Sí", "Cancelar");
    }

    private async void OnVerDetalleTapped(object sender, TappedEventArgs e)
    {
        var pedido = e.Parameter as PedidoLecturaDto;
        string detalleTexto = string.Join("\n", pedido.Detalles.Select(d => $"• {d.Cantidad}x {d.NombreProductoSnapshot}"));
        await DisplayAlert($"Pedido #{pedido.IdPedido}", detalleTexto, "Cerrar");
    }
}