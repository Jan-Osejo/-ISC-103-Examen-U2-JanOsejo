namespace CalculadoraRpn.API.Dtos
{
    public class PasoDto
    {
        public int Orden { get; set; }
        public string Token { get; set; } = "";
        public string Pila { get; set; } = "";
    }
}
