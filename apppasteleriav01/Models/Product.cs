using System;
using System.Text.Json.Serialization;

namespace apppasteleriav01.Models
{
    /// <summary>
    /// Clase Product mínima y didáctica.
    /// Usa string para Id para evitar problemas con UUID en deserialización.
    /// </summary>
    public class Product
    {
        [JsonPropertyName("idproducto")]
        public string IdProducto { get; set; } = string.Empty;

        [JsonPropertyName("nombreproducto")]
        public string NombreProducto { get; set; } = "Producto sin nombre";

        [JsonPropertyName("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [JsonPropertyName("categoria")]
        public string Categoria { get; set; } = string.Empty;

        [JsonPropertyName("imagen_url")]
        public string ImagenUrl { get; set; } = string.Empty;

        [JsonPropertyName("precio")]
        public decimal? Precio { get; set; } = 0m;

        // Propiedades de conveniencia para binding en la UI
        public string Nombre => NombreProducto;
        public string DescripcionCorta => string.IsNullOrWhiteSpace(Descripcion) ? "-" : Descripcion;
        public string Imagen => string.IsNullOrWhiteSpace(ImagenUrl) ? "placeholder.png" : ImagenUrl;
        public string PrecioFormateado => $"${(Precio ?? 0m):F2}";

        public override string ToString() => $"{NombreProducto} ({IdProducto}) - {PrecioFormateado}";
    }
}