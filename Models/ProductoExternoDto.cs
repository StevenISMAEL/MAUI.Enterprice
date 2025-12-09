using System.Text.Json.Serialization; // <--- ¡OJO! DEBE SER ESTE, NO NEWTONSOFT

namespace LogiEat.Mobile.Models
{
    public class ProductoExternoDto
    {
        [JsonPropertyName("idProducto")]
        public int IdProducto { get; set; }

        [JsonPropertyName("nombreProducto")]
        public string NombreProducto { get; set; }

        [JsonPropertyName("cantidad")]
        public int Cantidad { get; set; }

        [JsonPropertyName("precio")]
        public decimal Precio { get; set; }
    }
}