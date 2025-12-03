using LogiEat.Mobile.Services;
using System.Diagnostics; // Necesario para ver los logs

namespace LogiEat.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _apiService;

    public LoginPage(ApiService apiService)
    {
        InitializeComponent();
        _apiService = apiService;
    }

    // Este nombre "OnLoginClicked" DEBE ser idéntico al del XAML
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // 1. PRUEBA DE VIDA: Si no ves esto en la consola, el botón no está conectado.
        Debug.WriteLine("[LOGIEAT] --> ¡CLICK RECIBIDO EN LA VISTA! <--");
        LblEstado.Text = "Procesando clic...";

        // Deshabilitar botón para evitar doble clic
        var boton = sender as Button;
        if (boton != null) boton.IsEnabled = false;

        LoadingSpinner.IsVisible = true;
        LoadingSpinner.IsRunning = true;

        // Validar campos vacíos
        if (string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(TxtPassword.Text))
        {
            await DisplayAlert("Error", "Por favor escribe algo en usuario y contraseña", "OK");
            ResetUI(boton);
            return;
        }

        // Llamar al servicio
        var respuesta = await _apiService.Login(TxtEmail.Text, TxtPassword.Text);

        if (respuesta != null)
        {
            Debug.WriteLine($"[LOGIEAT] Token recibido: {respuesta.Token}");

            // Guardar token
            await SecureStorage.SetAsync("auth_token", respuesta.Token);

            LblEstado.Text = "¡Login Exitoso!";
            await DisplayAlert("Éxito", "Bienvenido al sistema", "Entrar");

            // Navegar al Home
            Application.Current.MainPage = new NavigationPage(new HomePage(Application.Current.Handler.MauiContext.Services));
        }
        else
        {
            Debug.WriteLine("[LOGIEAT] El servicio devolvió null (Login fallido)");
            LblEstado.Text = "Error de credenciales";
            await DisplayAlert("Error", "Usuario o contraseña incorrectos", "Reintentar");
        }

        ResetUI(boton);
    }

    private void ResetUI(Button boton)
    {
        LoadingSpinner.IsRunning = false;
        LoadingSpinner.IsVisible = false;
        if (boton != null) boton.IsEnabled = true;
    }
}