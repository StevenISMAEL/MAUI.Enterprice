using LogiEat.Mobile.Services;

namespace LogiEat.Mobile.Views;

public partial class HomePage : ContentPage
{
    // Usamos IServiceProvider para poder navegar de vuelta al Login obteniendo una nueva instancia
    private readonly IServiceProvider _serviceProvider;

    public HomePage(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Verificamos visualmente que el token sigue ahí
        var token = await SecureStorage.GetAsync("auth_token");
        if (!string.IsNullOrEmpty(token))
        {
            // Mostramos solo los últimos caracteres por seguridad
            LblTokenStatus.Text = $"Token Activo (Termina en ...{token.Substring(Math.Max(0, token.Length - 5))})";
        }
        else
        {
            LblTokenStatus.Text = "No hay token almacenado.";
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Salir", "¿Deseas cerrar sesión?", "Sí", "Cancelar");
        if (confirm)
        {
            // 1. Borramos el Token del "bolsillo" seguro
            SecureStorage.Remove("auth_token");

            // 2. Obtenemos una nueva página de Login limpia
            var loginPage = _serviceProvider.GetService<LoginPage>();

            // 3. Cambiamos la página principal de la App
            Application.Current.MainPage = loginPage;
        }
    }
}