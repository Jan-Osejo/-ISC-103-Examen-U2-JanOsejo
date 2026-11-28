using CalculadoraRpn.API.Dtos;

namespace CalculadoraRpn.API.Services
{
    public interface IRpnService
    {
        ResultadoRpnDto Evaluar(string expresion);

        List<OperadorDto> GetOperadores();
    }
}
