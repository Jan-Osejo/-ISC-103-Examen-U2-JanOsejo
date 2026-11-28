using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Entities;

namespace CalculadoraRpn.API.Mappers
{
    public class OperacionMapper
    {
        // Resultado del motor -> entidad lista para guardar (con sus pasos).
        public static OperacionEntity ResultadoToEntity(string expresion, ResultadoRpnDto resultado)
        {
            var id = Guid.NewGuid();
            var ahora = DateTime.UtcNow;

            var entity = new OperacionEntity
            {
                Id = id,
                CreateDate = ahora,
                Expresion = expresion,
                Resultado = resultado.Resultado,
                EsValida = resultado.EsValida,
                Error = resultado.Error
            };

            foreach (var paso in resultado.Pasos)
            {
                entity.Pasos.Add(new PasoEntity
                {
                    Id = Guid.NewGuid(),
                    CreateDate = ahora,
                    Orden = paso.Orden,
                    Token = paso.Token,
                    Pila = paso.Pila,
                    OperacionId = id
                });
            }

            return entity;
        }

        public static OperacionDto EntityToDto(OperacionEntity entity)
        {
            return new OperacionDto
            {
                Id = entity.Id,
                CreateDate = entity.CreateDate,
                Expresion = entity.Expresion,
                Resultado = entity.Resultado,
                EsValida = entity.EsValida,
                Error = entity.Error
            };
        }

        public static List<OperacionDto> ListEntityToListDto(List<OperacionEntity> entities)
        {
            return entities.Select(EntityToDto).ToList();
        }

        public static OperacionDetalleDto EntityToDetalleDto(OperacionEntity entity)
        {
            return new OperacionDetalleDto
            {
                Id = entity.Id,
                CreateDate = entity.CreateDate,
                Expresion = entity.Expresion,
                Resultado = entity.Resultado,
                EsValida = entity.EsValida,
                Error = entity.Error,
                Pasos = entity.Pasos
                    .OrderBy(p => p.Orden)
                    .Select(p => new PasoDto { Orden = p.Orden, Token = p.Token, Pila = p.Pila })
                    .ToList()
            };
        }
    }
}
