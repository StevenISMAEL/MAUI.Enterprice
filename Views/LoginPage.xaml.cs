using LogiEat.Mobile.Services;
using System.Diagnostics;

namespace LogiEat.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _apiService;

    public LoginPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (sender is Button btn) btn.IsEnabled = false;
        LoadingSpinner.IsVisible = true;
        LoadingSpinner.IsRunning = true;

        // Llamada a la API
        var respuesta = await _apiService.Login(TxtEmail.Text, TxtPassword.Text);

        LoadingSpinner.IsRunning = false;
        LoadingSpinner.IsVisible = false;
        if (sender is Button btnRestore) btnRestore.IsEnabled = true;

        if (respuesta != null)
        {
            // 1. Guardar Token
            await SecureStorage.SetAsync("auth_token", respuesta.Token);

            // 2. Guardar Rol (Si viene nulo, asumimos "Cliente")
            string rolGuardar = respuesta.Rol ?? "Cliente";
            await SecureStorage.SetAsync("auth_role", rolGuardar);

            // 3. (Opcional) Guardar nombre para mostrar "Hola Juan"
            if (!string.IsNullOrEmpty(respuesta.NombreCompleto))
                await SecureStorage.SetAsync("auth_name", respuesta.NombreCompleto);

            Debug.WriteLine($"[LOGIN] Rol guardado: {rolGuardar}");

            // Navegar al Home
            Application.Current.MainPage = new NavigationPage(new HomePage(Application.Current.Handler.MauiContext.Services));
        }
        else
        {
            await DisplayAlert("Error", "Credenciales incorrectas", "Ok");
        }
    }
}