using LogiEat.Mobile.Services;
using LogiEat.Mobile.Views; // Necesario para navegar al Login

namespace LogiEat.Mobile.Views;

public partial class HomePage : ContentPage
{
    private readonly IServiceProvider _serviceProvider;

    public HomePage(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
    }

    // Este método se ejecuta cada vez que la pantalla aparece
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ConfigurarVistaPorRol();
    }

    private async Task ConfigurarVistaPorRol()
    {
        // 1. Recuperar datos
        var rol = await SecureStorage.GetAsync("auth_role");
        var nombre = await SecureStorage.GetAsync("auth_name");

        // 2. Mostrar datos en cabecera
        LblNombreUsuario.Text = nombre ?? "Usuario";
        LblRolUsuario.Text = $"Perfil: {rol?.ToUpper()}";

        // 3. DECISIÓN LÓGICA: ¿Qué panel muestro?
        if (rol == "Admin")
        {
            PanelAdmin.IsVisible = true;   // Muestro herramientas de Admin
            PanelCliente.IsVisible = false; // Oculto botones de cliente
        }
        else
        {
            PanelAdmin.IsVisible = false;
            PanelCliente.IsVisible = true;  // Muestro botones de cliente
        }
    }

    // --- ACCIONES DE LOS BOTONES ---

    private async void OnNuevaEncomiendaClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cliente", "Aquí irás al formulario de envío.", "OK");
    }

    private async void OnPedirComidaClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cliente", "Aquí verás el menú.", "OK");
    }

    private async void OnAprobarPedidosClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Admin", "Aquí verás la lista de pendientes.", "OK");
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        // Limpiamos todo al salir
        SecureStorage.RemoveAll();

        // Volvemos al Login
        Application.Current.MainPage = _serviceProvider.GetService<LoginPage>();
    }
}