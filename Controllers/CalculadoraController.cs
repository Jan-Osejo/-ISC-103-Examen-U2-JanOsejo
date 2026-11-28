using CalculadoraRpn.API.Constants;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRpn.API.Controllers
{
    [ApiController]
    [Route("api/calculadora")]
    public class CalculadoraController : ControllerBase
    {
        private readonly IOperacionService _operacionService;
        private readonly IRpnService _rpnService;

        // Los servicios llegan por constructor (inyección de dependencias).
        public CalculadoraController(IOperacionService operacionService, IRpnService rpnService)
        {
            _operacionService = operacionService;
            _rpnService = rpnService;
        }

        [HttpPost("evaluar")]
        public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> Evaluar([FromBody] EvaluarDto dto)
        {
            var response = await _operacionService.EvaluarAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("operaciones")]
        public async Task<ActionResult<ResponseDto<List<OperacionDto>>>> GetAll()
        {
            var response = await _operacionService.GetAllAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("operaciones/{id:guid}")]
        public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> GetOne(Guid id)
        {
            var response = await _operacionService.GetOneAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("operaciones/{id:guid}")]
        public async Task<ActionResult<ResponseDto<Guid>>> Delete(Guid id)
        {
            var response = await _operacionService.DeleteAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("operadores")]
        public ActionResult<ResponseDto<List<OperadorDto>>> GetOperadores()
        {
            return StatusCode(HttpStatusCodeConstant.OK, new ResponseDto<List<OperadorDto>>
            {
                Status = true,
                Message = ResponseMessageConstant.Operators,
                Data = _rpnService.GetOperadores()
            });
        }
    }
}
