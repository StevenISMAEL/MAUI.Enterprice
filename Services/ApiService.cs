using LogiEat.Mobile.Models;
using System.Net.Http.Json;
using System.Diagnostics;

namespace LogiEat.Mobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        // ===========================================================================
        // INTERRUPTOR DE MODO: ¿DÓNDE QUIERES PROBAR?
        // true  = Usar Azure (Nube)
        // false = Usar tu PC (Local)
        private const bool UsarNube = true;
        // ===========================================================================

        // Configuración de URLs
        private const string UrlAzure = "https://apienterprice-cyeda5bcabgwfzep.canadacentral-01.azurewebsites.net/";

        // CAMBIA "5200" POR EL PUERTO QUE ENCONTRASTE EN EL PASO 1
        private const string PuertoLocal = "5062";
        // Lógica automática para elegir la URL correcta
        private static string UrlBase => UsarNube
            ? UrlAzure
            : (DeviceInfo.Platform == DevicePlatform.Android
                ? $"http://10.0.2.2:{PuertoLocal}/"  // Android ve a tu PC así
                : $"http://localhost:{PuertoLocal}/"); // Windows ve a tu PC así

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(UrlBase);

            // Timeout para que no se quede pensando eternamente si falla la red
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public async Task<LoginResponse> Login(string email, string password)
        {
            try
            {
                Debug.WriteLine($"[API] Conectando a: {UrlBase}api/ApiAuth/Login");

                var loginData = new LoginRequest { Email = email, Password = password };

                // NOTA: Asegúrate que tu API Local tenga el controlador en 'api/ApiAuth/Login'
                var response = await _httpClient.PostAsJsonAsync("api/ApiAuth/Login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<LoginResponse>();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"[API ERROR] {response.StatusCode}: {error}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[API EXCEPTION] {ex.Message}");
                // Tip: Si es error de conexión, suele ser porque la API no está corriendo 
                // o el puerto está mal.
                return null;
            }
        }
    }
}