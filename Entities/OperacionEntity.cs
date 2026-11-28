using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalculadoraRpn.API.Entities
{
    [Table("operaciones")]
    public class OperacionEntity : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        [Column("expresion")]
        public string Expresion { get; set; } = "";

        [Column("resultado")]
        public decimal? Resultado { get; set; }

        [Column("es_valida")]
        public bool EsValida { get; set; }

        [Column("error")]
        public string? Error { get; set; }

        // Navegación "uno" -> "muchos"
        public virtual List<PasoEntity> Pasos { get; set; } = new List<PasoEntity>();
    }
}
