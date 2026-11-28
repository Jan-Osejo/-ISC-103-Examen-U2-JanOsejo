using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Dtos.Common;

namespace CalculadoraRpn.API.Services
{
    public interface IOperacionService
    {
        Task<ResponseDto<OperacionDetalleDto>> EvaluarAsync(EvaluarDto dto);

        Task<ResponseDto<List<OperacionDto>>> GetAllAsync();

        Task<ResponseDto<OperacionDetalleDto>> GetOneAsync(Guid id);

        Task<ResponseDto<Guid>> DeleteAsync(Guid id);
    }
}
