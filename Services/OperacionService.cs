using CalculadoraRpn.API.Constants;
using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Mappers;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Services
{
    public class OperacionService : IOperacionService
    {
        private readonly CalculadoraDbContext _context;
        private readonly IRpnService _rpnService;

        public OperacionService(CalculadoraDbContext context, IRpnService rpnService)
        {
            _context = context;
            _rpnService = rpnService;
        }

        public async Task<ResponseDto<OperacionDetalleDto>> EvaluarAsync(EvaluarDto dto)
        {
            string expresion = (dto.Expresion ?? "").Trim();

            // 1) Evaluar (nunca lanza: los errores matemáticos vienen dentro del resultado)
            var resultado = _rpnService.Evaluar(expresion);

            // 2) Guardar SIEMPRE, sea válida o inválida
            var entity = OperacionMapper.ResultadoToEntity(expresion, resultado);
            _context.Operaciones.Add(entity);
            await _context.SaveChangesAsync();

            // 3) Responder: 200 si es válida, 400 si no (el error va en el mensaje)
            return new ResponseDto<OperacionDetalleDto>
            {
                StatusCode = resultado.EsValida ? HttpStatusCodeConstant.OK : HttpStatusCodeConstant.BadRequest,
                Status = resultado.EsValida,
                Message = resultado.EsValida ? ResponseMessageConstant.Evaluated : resultado.Error,
                Data = OperacionMapper.EntityToDetalleDto(entity)
            };
        }

        public async Task<ResponseDto<List<OperacionDto>>> GetAllAsync()
        {
            var operaciones = await _context.Operaciones
                .OrderByDescending(o => o.CreateDate) // la más reciente primero
                .ToListAsync();

            return new ResponseDto<List<OperacionDto>>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.Found,
                Data = OperacionMapper.ListEntityToListDto(operaciones)
            };
        }

        public async Task<ResponseDto<OperacionDetalleDto>> GetOneAsync(Guid id)
        {
            var entity = await _context.Operaciones
                .Include(o => o.Pasos)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (entity is null)
            {
                return new ResponseDto<OperacionDetalleDto>
                {
                    StatusCode = HttpStatusCodeConstant.NotFound,
                    Status = false,
                    Message = ResponseMessageConstant.NotFound
                };
            }

            return new ResponseDto<OperacionDetalleDto>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.Found,
                Data = OperacionMapper.EntityToDetalleDto(entity)
            };
        }

        public async Task<ResponseDto<Guid>> DeleteAsync(Guid id)
        {
            var entity = await _context.Operaciones
                .Include(o => o.Pasos)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (entity is null)
            {
                return new ResponseDto<Guid>
                {
                    StatusCode = HttpStatusCodeConstant.NotFound,
                    Status = false,
                    Message = ResponseMessageConstant.NotFound
                };
            }

            // Los pasos se eliminan junto con la operación (cascada configurada en el DbContext).
            _context.Operaciones.Remove(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<Guid>
            {
                StatusCode = HttpStatusCodeConstant.OK,
                Status = true,
                Message = ResponseMessageConstant.Deleted,
                Data = id
            };
        }
    }
}
