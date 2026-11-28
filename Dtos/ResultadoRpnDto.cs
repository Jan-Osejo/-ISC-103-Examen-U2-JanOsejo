namespace CalculadoraRpn.API.Dtos
{
    /// <summary>Resultado interno del motor RPN (válida o no, resultado, error y pasos).</summary>
    public class ResultadoRpnDto
    {
        public bool EsValida { get; set; }
        public decimal? Resultado { get; set; }
        public string? Error { get; set; }
        public List<PasoDto> Pasos { get; set; } = new List<PasoDto>();
    }
}
