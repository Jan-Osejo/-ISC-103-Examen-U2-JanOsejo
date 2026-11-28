namespace CalculadoraRpn.API.Dtos
{
    /// <summary>DTO de salida para el detalle: la operación más sus pasos.</summary>
    public class OperacionDetalleDto : OperacionDto
    {
        public List<PasoDto> Pasos { get; set; } = new List<PasoDto>();
    }
}
