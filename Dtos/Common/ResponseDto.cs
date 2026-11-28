using System.Text.Json.Serialization;

namespace CalculadoraRpn.API.Dtos.Common
{
    /// <summary>
    /// Formato estándar de TODAS las respuestas. StatusCode lo usa el controlador
    /// para el código HTTP y no se serializa (igual que en RRHH.API).
    /// </summary>
    public class ResponseDto<T>
    {
        [JsonIgnore]
        public int StatusCode { get; set; }

        public bool Status { get; set; }

        public string? Message { get; set; }

        public T? Data { get; set; }
    }
}
