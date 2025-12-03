using System;
using System.Collections.Generic;
using System.Text;

namespace LogiEat.Mobile.Models
{
    // Lo que enviamos a la API
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    // Lo que la API nos responde
    public class LoginResponse
    {
        public string Token { get; set; } // La "pulsera VIP"
        public string NombreUsuario { get; set; } // Opcional, si la API lo devuelve
        public DateTime Expiracion { get; set; }
    }
}