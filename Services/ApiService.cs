using LogiEat.Mobile.Models;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Diagnostics;
using System.Text.Json; // Necesario para las opciones JSON

namespace LogiEat.Mobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        // Opciones para que no falle por mayúsculas/minúsculas
        private readonly JsonSerializerOptions _jsonOptions;

        // ===========================================================================
        // ☁️ CONFIGURACIÓN DE APIS (PRODUCCIÓN AZURE)
        // ===========================================================================

        // 1. API DE SEGURIDAD (Login)
        private const string UrlAuth = "https://apienterprice-cyeda5bcabgwfzep.canadacentral-01.azurewebsites.net/";

        // 2. API DE PEDIDOS (Tu nueva API)
        private const string UrlPedidos = "https://pedidos-api-logieat-hndadee6fcbda0d2.canadacentral-01.azurewebsites.net/";

        // 3. API DE PRODUCTOS (Compañero)
        private const string UrlProductos = "https://app-inventario.azurewebsites.net/api/";

        // ===========================================================================

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);

            // Configuración para ser tolerante con el JSON
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        // 🧠 CEREBRO DEL SERVICIO: Elige la URL correcta según lo que pidas
        private string GetUrl(string endpoint)
        {
            // Si es autenticación -> Servidor de Auth
            if (endpoint.Contains("ApiAuth"))
                return $"{UrlAuth}{endpoint}";

            // Si es pedidos -> Servidor de Pedidos
            return $"{UrlPedidos}{endpoint}";
        }

        // 1. LOGIN
        public async Task<LoginResponse> Login(string email, string password)
        {
            try
            {
                string url = GetUrl("api/ApiAuth/Login");
                var response = await _httpClient.PostAsJsonAsync(url, new LoginRequest { Email = email, Password = password }, _jsonOptions);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<LoginResponse>(_jsonOptions);
                }
                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOGIN ERROR] {ex.Message}");
                return null;
            }
        }

        // 2. CREAR PEDIDO
        public async Task<bool> CrearPedido(List<ProductoItemDto> productos)
        {
            try
            {
                var token = await SecureStorage.GetAsync("auth_token");
                if (string.IsNullOrEmpty(token)) return false;

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                string url = GetUrl("api/Pedidos/Crear");
                Debug.WriteLine($"[PEDIDO] Enviando a: {url}");

                var response = await _httpClient.PostAsJsonAsync(url, new CrearPedidoDto { Productos = productos }, _jsonOptions);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"[PEDIDO ERROR] {response.StatusCode}: {error}");
                }

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[PEDIDO EXCEPTION] {ex.Message}");
                return false;
            }
        }

        // 3. OBTENER MENÚ REAL (Productos del compañero)
        public async Task<List<ProductoExternoDto>> ObtenerMenuReal()
        {
            try
            {
                // GET https://app-inventario.../api/Productos
                string urlCompleta = UrlProductos + "Productos";
                Debug.WriteLine($"[AMIGO] Consultando: {urlCompleta}");

                var response = await _httpClient.GetAsync(urlCompleta);

                if (response.IsSuccessStatusCode)
                {
                    // LEER COMO TEXTO PRIMERO PARA DEPURAR
                    var jsonString = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"[AMIGO JSON] {jsonString}"); // <--- Mira esto en la consola si sigue fallando

                    // Deserializar con opciones flexibles
                    return JsonSerializer.Deserialize<List<ProductoExternoDto>>(jsonString, _jsonOptions);
                }

                Debug.WriteLine($"[AMIGO ERROR] Status: {response.StatusCode}");
                return new List<ProductoExternoDto>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AMIGO EXCEPTION] {ex.Message}");
                return new List<ProductoExternoDto>();
            }
        }

        // 4. OBTENER MIS PEDIDOS Y PENDIENTES
        public async Task<List<PedidoLecturaDto>> ObtenerMisPedidos() => await GetPedidosGenerico("api/Pedidos/MisPedidos");
        public async Task<List<PedidoLecturaDto>> ObtenerPendientes() => await GetPedidosGenerico("api/Pedidos/Pendientes");

        // Método genérico restaurado
        private async Task<List<PedidoLecturaDto>> GetPedidosGenerico(string endpoint)
        {
            try
            {
                var token = await SecureStorage.GetAsync("auth_token");
                if (string.IsNullOrEmpty(token)) return new List<PedidoLecturaDto>();

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                string url = GetUrl(endpoint);
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<PedidoLecturaDto>>(_jsonOptions);
                }
                return new List<PedidoLecturaDto>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[GET ERROR] {ex.Message}");
                return new List<PedidoLecturaDto>();
            }
        }

        // 5. CAMBIAR ESTADO (Admin)
        public async Task<bool> CambiarEstadoPedido(int idPedido, string nuevoEstado)
        {
            try
            {
                var token = await SecureStorage.GetAsync("auth_token");
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                string url = GetUrl($"api/Pedidos/CambiarEstado/{idPedido}");

                var response = await _httpClient.PutAsJsonAsync(url, nuevoEstado, _jsonOptions);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[PUT ERROR] {ex.Message}");
                return false;
            }
        }
    }
}