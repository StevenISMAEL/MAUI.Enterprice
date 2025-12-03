using LogiEat.Mobile.Models;
using System.Net.Http.Json;
using System.Diagnostics; // Necesario para imprimir logs de debug

namespace LogiEat.Mobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        // ---------------------------------------------------------
        // CAMBIA ESTO A 'false' CUANDO TUS COMPAÑEROS TERMINEN LA API
        private bool _usarModoFake = true;
        // ---------------------------------------------------------

        public ApiService()
        {
            _httpClient = new HttpClient();

            // Movemos la lógica aquí para evitar errores de inicialización estática
            string urlBase = DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5001/api"
                : "http://localhost:5001/api";

            _httpClient.BaseAddress = new Uri(urlBase);
        }

        public async Task<LoginResponse> Login(string email, string password)
        {
            Debug.WriteLine($"[LOGIEAT] Intentando login para: {email}. Modo Fake: {_usarModoFake}");

            // MODO FAKE: Para probar tu App sin necesitar la API real
            if (_usarModoFake)
            {
                await Task.Delay(1000); // Simulamos espera

                // Simulación: Solo dejamos pasar si el password es "123456"
                if (password == "123456")
                {
                    Debug.WriteLine("[LOGIEAT] Login FAKE exitoso. Retornando token.");
                    return new LoginResponse
                    {
                        Token = "token_falso_de_prueba_abc123",
                        NombreUsuario = "Usuario de Prueba",
                        Expiracion = DateTime.Now.AddHours(1)
                    };
                }
                else
                {
                    Debug.WriteLine($"[LOGIEAT] Login FAKE fallido. Contraseña '{password}' incorrecta. Se esperaba '123456'.");
                    return null; // Credenciales incorrectas simuladas
                }
            }

            // MODO REAL: Esto se ejecuta cuando _usarModoFake es false
            try
            {
                var loginData = new LoginRequest { Email = email, Password = password };
                var response = await _httpClient.PostAsJsonAsync("/auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine("[LOGIEAT] Login REAL exitoso.");
                    return await response.Content.ReadFromJsonAsync<LoginResponse>();
                }
                else
                {
                    Debug.WriteLine($"[LOGIEAT] Error en API Real. Status: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOGIEAT] Excepción de conexión: {ex.Message}");
                return null;
            }
        }
    }
}