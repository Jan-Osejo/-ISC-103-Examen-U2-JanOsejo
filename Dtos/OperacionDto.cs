namespace CalculadoraRpn.API.Dtos
{
    /// <summary>DTO de salida para el historial.</summary>
    public class OperacionDto
    {
        public Guid Id { get; set; }
        public DateTime CreateDate { get; set; }
        public string Expresion { get; set; } = "";
        public decimal? Resultado { get; set; }
        public bool EsValida { get; set; }
        public string? Error { get; set; }
    }
}
